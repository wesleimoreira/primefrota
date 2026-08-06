using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using API.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace API.Controllers {
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration,
        AppDbContext dbContext,
        ISmsService smsService,
        IEmailService emailService,
        ILogger<AuthController> logger) : ControllerBase {
        [HttpPost("login")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto) {
            // Verificação do usuário master (credenciais na configuração, sem registro no banco)
            string? masterEmail = configuration["Master:Email"];
            string? masterPwd   = configuration["Master:Password"];

            if (!string.IsNullOrEmpty(masterEmail) &&
                string.Equals(dto.Email, masterEmail, StringComparison.OrdinalIgnoreCase)) {
                if (string.IsNullOrEmpty(masterPwd) || !string.Equals(dto.Password, masterPwd))
                    return Unauthorized(new { error = "Credenciais inválidas." });

                string masterToken = GenerateMasterJwtToken(masterEmail);
                return Ok(new { accessToken = masterToken, refreshToken = (string?)null });
            }

            ApplicationUser? user = await userManager.FindByEmailAsync(dto.Email);

            if (user == null) {
                return Unauthorized(new { error = "Credenciais inválidas." });
            }

            Microsoft.AspNetCore.Identity.SignInResult result = await signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);

            if (result.IsLockedOut) {
                return Unauthorized(new { error = "Conta bloqueada temporariamente. Tente novamente em alguns minutos." });
            }

            if (!result.Succeeded) {
                return Unauthorized(new { error = "Credenciais inválidas." });
            }

            string accessToken = await GenerateJwtToken(user);
            (RefreshToken _, string? rawToken) = await GenerateRefreshToken(user.Id);

            return Ok(new { accessToken, refreshToken = rawToken });
        }

        [HttpPost("refresh")]
        [AllowAnonymous]
        [EnableRateLimiting("auth_refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto) {
            string tokenHash = RefreshToken.Hash(dto.RefreshToken);
            RefreshToken? storedToken = await dbContext.RefreshTokens.FirstOrDefaultAsync(r => r.TokenHash == tokenHash);

            // Cenário 1: token não existe no banco — inválido ou fabricado
            if (storedToken == null)
                return Unauthorized(new { error = "Refresh token inválido ou expirado." });

            // Cenário 2: token expirou naturalmente — usuário precisa fazer login novamente
            if (storedToken.IsExpired)
                return Unauthorized(new { error = "Refresh token inválido ou expirado." });

            // Cenário 3: token revogado mas ainda dentro do prazo de validade.
            // Indica que o token foi usado mais de uma vez — possível replay attack
            // (token roubado sendo reutilizado após o cliente legítimo já ter rotacionado).
            // Medida: revogar TODOS os tokens ativos deste usuário para forçar novo login.
            if (storedToken.IsRevoked) {
                List<RefreshToken> activeTokens = await dbContext.RefreshTokens.Where(r => r.UserId == storedToken.UserId && r.RevokedAt == null).ToListAsync();

                foreach (RefreshToken t in activeTokens)
                    t.Revoke();

                await dbContext.SaveChangesAsync();

                logger.LogWarning("Possible refresh token replay attack for user {UserId}. " + "{Count} active token(s) revoked.", storedToken.UserId, activeTokens.Count);

                return Unauthorized(new { error = "Sessão encerrada por segurança. Faça login novamente." });
            }

            // Cenário 4 (caminho normal): token ativo — rotação
            storedToken.Revoke();

            ApplicationUser? user = await userManager.FindByIdAsync(storedToken.UserId);
            if (user == null)
                return Unauthorized(new { error = "Usuário não encontrado." });

            string newAccessToken = await GenerateJwtToken(user);
            (RefreshToken _, string? newRawToken) = await GenerateRefreshToken(user.Id);

            await dbContext.SaveChangesAsync();

            return Ok(new { accessToken = newAccessToken, refreshToken = newRawToken });
        }

        [HttpPost("revoke")]
        [Authorize]
        public async Task<IActionResult> Revoke() {
            string? userId = User.FindFirstValue("sub");
            List<RefreshToken> tokens = await dbContext.RefreshTokens
                .Where(r => r.UserId == userId && r.RevokedAt == null)
                .ToListAsync();

            foreach (var token in tokens) {
                token.Revoke();
            }

            await dbContext.SaveChangesAsync();
            return Ok(new { message = "Todos os tokens foram revogados." });
        }

        [HttpPost("forgot-password")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto) {
            // Always return success to prevent email enumeration
            var successMessage = new { message = "Se o e-mail estiver cadastrado, um código de recuperação será enviado." };

            ApplicationUser? user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return Ok(successMessage);

            // Invalidate previous codes for this user
            List<PasswordResetCode> previousCodes = await dbContext.PasswordResetCodes.Where(c => c.UserId == user.Id && c.UsedAt == null).ToListAsync();

            foreach (PasswordResetCode prev in previousCodes)
                prev.MarkAsUsed();

            // Generate new 6-digit code
            var resetCode = new PasswordResetCode(user.Id);
            dbContext.PasswordResetCodes.Add(resetCode);
            await dbContext.SaveChangesAsync();

            if (!string.IsNullOrEmpty(user.PhoneNumber)) {
                await smsService.SendAsync(user.PhoneNumber, $"Frota - Código de recuperação de senha: {resetCode.Code}. Válido por 10 minutos.");
            }

            await emailService.SendAsync(
                dto.Email,
                "Frota - Recuperação de Senha",
                $"<p>Seu código de recuperação de senha é: <strong>{resetCode.Code}</strong></p><p>Este código é válido por 10 minutos.</p>");

            return Ok(successMessage);
        }

        [HttpPost("reset-password")]
        [AllowAnonymous]
        [EnableRateLimiting("auth")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto) {
            ApplicationUser? user = await userManager.FindByEmailAsync(dto.Email);
            if (user == null)
                return BadRequest(new { error = "Código inválido ou expirado." });

            PasswordResetCode? resetCode = await dbContext.PasswordResetCodes.Where(c => c.UserId == user.Id && c.Code == dto.Code).OrderByDescending(c => c.CreatedAt).FirstOrDefaultAsync();

            if (resetCode == null || !resetCode.IsValid)
                return BadRequest(new { error = "Código inválido ou expirado." });

            // Reset password via Identity
            string resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
            IdentityResult result = await userManager.ResetPasswordAsync(user, resetToken, dto.NewPassword);

            if (!result.Succeeded)
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

            // Mark code as used
            resetCode.MarkAsUsed();
            await dbContext.SaveChangesAsync();

            // Revoke all refresh tokens for security
            List<RefreshToken> tokens = await dbContext.RefreshTokens.Where(r => r.UserId == user.Id && r.RevokedAt == null).ToListAsync();

            foreach (RefreshToken token in tokens)
                token.Revoke();

            await dbContext.SaveChangesAsync();

            return Ok(new { message = "Senha redefinida com sucesso." });
        }

        [HttpPost("register")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto) {
            string[] validRoles = ["Admin", "Administrativo", "Motorista"];

            if (!validRoles.Contains(dto.Role)) {
                return BadRequest(new { error = "Role inválida. Use 'Administrativo' ou 'Motorista'." });
            }

            ApplicationUser? caller = await userManager.GetUserAsync(User);
            var user = new ApplicationUser {
                UserName = dto.Email,
                Email = dto.Email,
                EmailConfirmed = true,
                Nome = dto.Email,
                Ativo = true,
                EmpresaId = caller?.EmpresaId ?? Guid.Empty,
                MotoristaId = dto.Role == "Motorista" ? dto.MotoristaId : null
            };

            IdentityResult result = await userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded) {
                return BadRequest(new { errors = result.Errors.Select(e => e.Description) });
            }

            await userManager.AddToRoleAsync(user, dto.Role);

            return Ok(new { message = $"Usuário criado com a role '{dto.Role}'." });
        }

        private string GenerateMasterJwtToken(string email) {
            var claims = new List<Claim> {
                new(JwtRegisteredClaimNames.Sub, "master"),
                new(JwtRegisteredClaimNames.Email, email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("role", "Master"),
                new("empresaId", Guid.Empty.ToString()),
                new("plano", "Profissional"),
                new("planoAtivo", "true")
            };

            var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            DateTime exp = DateTime.UtcNow.AddMinutes(double.Parse(configuration["Jwt:AccessTokenExpirationInMinutes"]!));

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: exp,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<string> GenerateJwtToken(ApplicationUser user) {
            IList<string> roles = await userManager.GetRolesAsync(user);

            // Busca o plano atual da empresa — IgnoreQueryFilters garante acesso
            // durante login (sem tenant resolvido) e refresh (tenant do usuário anterior).
            Empresa? empresa = await dbContext.Empresas
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(e => e.Id == user.EmpresaId);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email!),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("empresaId", user.EmpresaId.ToString()),
                new("plano", (empresa?.Plano ?? Domain.Enums.TipoPlano.Trial).ToString()),
                new("planoAtivo", (empresa?.PlanoAtivo ?? false).ToString().ToLowerInvariant())
            };

            // Claim motoristaId — emitido apenas quando o usuário tem vínculo com um Motorista
            if (user.MotoristaId.HasValue)
                claims.Add(new Claim("motoristaId", user.MotoristaId.Value.ToString()));

            claims.AddRange(roles.Select(role => new Claim("role", role)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            DateTime expiration = DateTime.UtcNow.AddMinutes(double.Parse(configuration["Jwt:AccessTokenExpirationInMinutes"]!));

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<(RefreshToken Entity, string RawToken)> GenerateRefreshToken(string userId) {
            int expirationDays = int.Parse(configuration["Jwt:RefreshTokenExpirationInDays"] ?? "7");
            (RefreshToken? entity, string? rawToken) = RefreshToken.Create(userId, expirationDays);
            dbContext.RefreshTokens.Add(entity);
            await dbContext.SaveChangesAsync();
            return (entity, rawToken);
        }
    }
}
