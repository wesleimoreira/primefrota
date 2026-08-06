using Domain.Core;
using Domain.Enums;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Entities {
    public class Veiculo : Entity {
        public Guid EmpresaId { get; private set; }
        public string Modelo { get; private set; } = null!;
        public string Marca { get; private set; } = null!;
        public int AnoFabricacao { get; private set; }
        public int Quilometragem { get; private set; }
        public Placa Placa { get; private set; } = null!;
        public TipoCombustivel Combustivel { get; private set; }
        public StatusVeiculo Status { get; private set; }
        public CategoriaCNH CategoriaMinimaCNH { get; private set; }
        public DateTime? VencimentoIPVA { get; private set; }
        public DateTime? VencimentoLicenciamento { get; private set; }
        public DateTime? VencimentoSeguro { get; private set; }

        private readonly List<Manutencao> _manutencoes = new();
        public IReadOnlyCollection<Manutencao> Manutencoes => _manutencoes.AsReadOnly();

        private readonly List<Abastecimento> _abastecimentos = new();
        public IReadOnlyCollection<Abastecimento> Abastecimentos => _abastecimentos.AsReadOnly();

        private readonly List<Viagem> _viagens = new();
        public IReadOnlyCollection<Viagem> Viagens => _viagens.AsReadOnly();

        private readonly List<Pneu> _pneus = new();
        public IReadOnlyCollection<Pneu> Pneus => _pneus.AsReadOnly();

        private readonly List<AgendamentoManutencao> _agendamentos = new();
        public IReadOnlyCollection<AgendamentoManutencao> Agendamentos => _agendamentos.AsReadOnly();

        public double? UltimaLatitude { get; private set; }
        public double? UltimaLongitude { get; private set; }
        public DateTime? UltimaAtualizacaoGps { get; private set; }

        public bool EmManutencaoAtiva => Status == StatusVeiculo.EmManutencao;

        public bool DocumentacaoRegular =>
            VencimentoIPVA != null && VencimentoIPVA >= DateTime.Today &&
            VencimentoLicenciamento != null && VencimentoLicenciamento >= DateTime.Today &&
            VencimentoSeguro != null && VencimentoSeguro >= DateTime.Today;

        public List<string> DocumentosProximosVencimento {
            get {
                var lista = new List<string>();
                DateTime limite = DateTime.Today.AddDays(30);
                if (VencimentoIPVA != null && VencimentoIPVA <= limite && VencimentoIPVA >= DateTime.Today)
                    lista.Add("IPVA");
                if (VencimentoLicenciamento != null && VencimentoLicenciamento <= limite && VencimentoLicenciamento >= DateTime.Today)
                    lista.Add("Licenciamento");
                if (VencimentoSeguro != null && VencimentoSeguro <= limite && VencimentoSeguro >= DateTime.Today)
                    lista.Add("Seguro");
                return lista;
            }
        }

        protected Veiculo() { }

        public Veiculo(Guid empresaId, string marca, string modelo, int anoFabricacao, string placa, TipoCombustivel combustivel, CategoriaCNH categoriaMinimaCNH = CategoriaCNH.B, int quilometragem = 0) {
            ValidateDomain(marca, modelo, anoFabricacao);
            EmpresaId = empresaId;
            Marca = marca;
            Modelo = modelo;
            AnoFabricacao = anoFabricacao;
            Placa = new Placa(placa);
            Combustivel = combustivel;
            CategoriaMinimaCNH = categoriaMinimaCNH;
            Quilometragem = quilometragem;
            Status = StatusVeiculo.Ativo;
        }

        public void AtualizarQuilometragem(int novaKm) {
            DomainException.When(novaKm <= Quilometragem, "A nova quilometragem deve ser maior que a atual.");
            DomainException.When(novaKm - Quilometragem > 10000, "Salto de quilometragem superior a 10.000 km não é permitido.");
            Quilometragem = novaKm;
            SetUpdatedAt();
        }

        public void EnviarParaManutencao() {
            if (Status == StatusVeiculo.Desativado) throw new DomainException("Veículo desativado não pode ir para manutenção.");
            Status = StatusVeiculo.EmManutencao;
            SetUpdatedAt();
        }

        public void LiberarDaManutencao() {
            if (Status != StatusVeiculo.EmManutencao) throw new DomainException("O veículo não está em manutenção.");
            Status = StatusVeiculo.Ativo;
            SetUpdatedAt();
        }

        public void Desativar() {
            DomainException.When(Status == StatusVeiculo.EmManutencao, "Veículo em manutenção não pode ser desativado.");
            Status = StatusVeiculo.Desativado;
            SetUpdatedAt();
        }

        public void Atualizar(string marca, string modelo, int ano, TipoCombustivel combustivel, CategoriaCNH categoriaMinimaCNH, int quilometragem = 0) {
            ValidateDomain(marca, modelo, ano);
            Marca = marca;
            Modelo = modelo;
            AnoFabricacao = ano;
            Combustivel = combustivel;
            CategoriaMinimaCNH = categoriaMinimaCNH;
            Quilometragem = quilometragem;
            SetUpdatedAt();
        }

        public void AtualizarDocumentos(DateTime? ipva, DateTime? licenciamento, DateTime? seguro) {
            VencimentoIPVA = ipva;
            VencimentoLicenciamento = licenciamento;
            VencimentoSeguro = seguro;
            SetUpdatedAt();
        }

        public void AtualizarPosicaoGps(double latitude, double longitude) {
            UltimaLatitude = latitude;
            UltimaLongitude = longitude;
            UltimaAtualizacaoGps = DateTime.UtcNow;
            SetUpdatedAt();
        }

        private static void ValidateDomain(string marca, string modelo, int ano) {
            DomainException.When(string.IsNullOrEmpty(marca), "Marca é obrigatória.");
            DomainException.When(string.IsNullOrEmpty(modelo), "Modelo é obrigatório.");
            DomainException.When(ano < 1950, "Ano de fabricação inválido.");
            DomainException.When(ano > DateTime.Now.Year + 1, "Ano de fabricação não pode ser futuro.");
        }
    }
}
