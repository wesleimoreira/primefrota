using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Tests.Entities
{
    public class VeiculoTests
    {
        private static Veiculo CriarVeiculo(int quilometragem = 10_000) =>
            new(Guid.NewGuid(), "Fiat", "Strada", 2023, "ABC1D23", TipoCombustivel.Flex,
                quilometragem: quilometragem);

        [Fact]
        public void CriarVeiculoValido_ComecaAtivo()
        {
            Veiculo veiculo = CriarVeiculo();

            Assert.Equal(StatusVeiculo.Ativo, veiculo.Status);
            Assert.False(veiculo.EmManutencaoAtiva);
            Assert.Equal("ABC1D23", (string)veiculo.Placa);
        }

        [Theory]
        [InlineData("", "Strada", 2023)]
        [InlineData("Fiat", "", 2023)]
        [InlineData("Fiat", "Strada", 1949)]
        public void CriarVeiculoComDadosInvalidos_LancaDomainException(
            string marca, string modelo, int ano)
        {
            Assert.Throws<DomainException>(() =>
                new Veiculo(Guid.NewGuid(), marca, modelo, ano, "ABC1D23", TipoCombustivel.Flex));
        }

        [Fact]
        public void AtualizarQuilometragem_MaiorQueAtual_Atualiza()
        {
            Veiculo veiculo = CriarVeiculo();

            veiculo.AtualizarQuilometragem(10_500);

            Assert.Equal(10_500, veiculo.Quilometragem);
        }

        [Theory]
        [InlineData(10_000)]
        [InlineData(9_000)]
        [InlineData(25_000)]
        public void AtualizarQuilometragemInvalida_LancaDomainException(int novaKm)
        {
            Veiculo veiculo = CriarVeiculo();

            Assert.Throws<DomainException>(() => veiculo.AtualizarQuilometragem(novaKm));
        }

        [Fact]
        public void FluxoManutencao_EnviarELiberar_AlteraStatus()
        {
            Veiculo veiculo = CriarVeiculo();

            veiculo.EnviarParaManutencao();
            Assert.True(veiculo.EmManutencaoAtiva);
            Assert.Throws<DomainException>(() => veiculo.Desativar());

            veiculo.LiberarDaManutencao();
            Assert.Equal(StatusVeiculo.Ativo, veiculo.Status);
        }

        [Fact]
        public void LiberarDaManutencao_SemEstarEmManutencao_LancaDomainException()
        {
            Veiculo veiculo = CriarVeiculo();

            Assert.Throws<DomainException>(() => veiculo.LiberarDaManutencao());
        }

        [Fact]
        public void DocumentacaoRegular_ComVencimentosFuturos_RetornaVerdadeiro()
        {
            Veiculo veiculo = CriarVeiculo();
            DateTime futuro = DateTime.Today.AddDays(90);

            veiculo.AtualizarDocumentos(futuro, futuro, futuro);

            Assert.True(veiculo.DocumentacaoRegular);
            Assert.Empty(veiculo.DocumentosProximosVencimento);
        }

        [Fact]
        public void DocumentosProximosVencimento_DentroDe30Dias_ListaDocumento()
        {
            Veiculo veiculo = CriarVeiculo();

            veiculo.AtualizarDocumentos(
                DateTime.Today.AddDays(10),
                DateTime.Today.AddDays(90),
                DateTime.Today.AddDays(90));

            Assert.Contains("IPVA", veiculo.DocumentosProximosVencimento);
        }
    }
}
