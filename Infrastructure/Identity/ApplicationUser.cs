using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity {
    public class ApplicationUser : IdentityUser {
        public string Nome { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public Guid EmpresaId { get; set; }

        /// <summary>
        /// Vínculo com a entidade Motorista do domínio.
        /// Definido ao criar usuário com role "Motorista" via POST /api/auth/register.
        /// Permite emitir o claim "motoristaId" no JWT e filtrar dados do motorista.
        /// </summary>
        public Guid? MotoristaId { get; set; }
    }
}
