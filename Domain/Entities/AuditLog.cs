namespace Domain.Entities {
    public class AuditLog {
        public Guid Id { get; private set; }
        public Guid? EmpresaId { get; private set; }

        // ApplicationUser.Id (string GUID) — null em operações de sistema/seed
        public string? UserId { get; private set; }
        // Armazenado para exibição sem JOIN
        public string? UserEmail { get; private set; }

        // Nome da classe da entidade auditada (ex: "Veiculo", "Motorista")
        public string Entidade { get; private set; } = string.Empty;
        public Guid EntidadeId { get; private set; }

        // "Criado" | "Alterado" | "Excluído"
        public string Acao { get; private set; } = string.Empty;

        // JSON com lista de campos alterados: [{ Campo, Antes, Depois }]
        // Preenchido somente em Acao == "Alterado"
        public string? Detalhes { get; private set; }

        public DateTime Timestamp { get; private set; }

        protected AuditLog() { }

        public AuditLog(Guid? empresaId, string? userId, string? userEmail, string entidade, Guid entidadeId, string acao, string? detalhes = null) {
            Id = Guid.NewGuid();
            EmpresaId = empresaId;
            UserId = userId;
            UserEmail = userEmail;
            Entidade = entidade;
            EntidadeId = entidadeId;
            Acao = acao;
            Detalhes = detalhes;
            Timestamp = DateTime.UtcNow;
        }
    }
}
