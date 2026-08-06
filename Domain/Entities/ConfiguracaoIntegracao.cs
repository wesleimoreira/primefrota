using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities {
    public class ConfiguracaoIntegracao : Entity {
        public Guid EmpresaId { get; private set; }
        public TipoIntegracao Tipo { get; private set; }
        public string Provedor { get; private set; } = null!;
        public Dictionary<string, string> Configuracoes { get; private set; } = new();
        public bool Ativo { get; private set; }      

        protected ConfiguracaoIntegracao() { }

        public ConfiguracaoIntegracao(Guid empresaId, TipoIntegracao tipo, string provedor,
            Dictionary<string, string> configuracoes, bool ativo = true) {
            DomainException.When(string.IsNullOrWhiteSpace(provedor), "Provedor e obrigatorio.");

            EmpresaId = empresaId;
            Tipo = tipo;
            Provedor = provedor;
            Configuracoes = configuracoes ?? [];
            Ativo = ativo;
        }

        public void Atualizar(string provedor, Dictionary<string, string> configuracoes, bool ativo) {
            DomainException.When(string.IsNullOrWhiteSpace(provedor), "Provedor e obrigatorio.");
            Provedor = provedor;
            Configuracoes = configuracoes ?? [];
            Ativo = ativo;
            SetUpdatedAt();
        }

        public string? GetConfig(string chave) => Configuracoes.GetValueOrDefault(chave);
    }
}
