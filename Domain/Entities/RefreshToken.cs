using System.Security.Cryptography;
using System.Text;

namespace Domain.Entities {
    public class RefreshToken {
        public Guid Id { get; private set; }

        /// <summary>
        /// SHA-256 do token bruto. Apenas o hash é persistido;
        /// o valor original é enviado ao cliente e nunca armazenado.
        /// </summary>
        public string TokenHash { get; private set; } = string.Empty;

        public string UserId { get; private set; } = string.Empty;
        public DateTime ExpiresAt { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? RevokedAt { get; private set; }
        public bool IsRevoked => RevokedAt != null;
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
        public bool IsActive => !IsRevoked && !IsExpired;

        private RefreshToken() { }

        /// <summary>
        /// Cria um par (entidade, tokenBruto).
        /// Persista apenas a entidade; envie tokenBruto ao cliente.
        /// </summary>
        public static (RefreshToken Entity, string RawToken) Create(string userId, int expirationDays) {
            string rawToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var entity = new RefreshToken {
                Id = Guid.NewGuid(),
                TokenHash = Hash(rawToken),
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(expirationDays)
            };
            return (entity, rawToken);
        }

        /// <summary>Computa o SHA-256 hex do token para busca no banco.</summary>
        public static string Hash(string rawToken) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));

        public void Revoke() {
            RevokedAt = DateTime.UtcNow;
        }
    }
}
