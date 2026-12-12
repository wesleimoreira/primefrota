using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Tests.ValueObjects
{
    public class PlacaTests
    {
        [Theory]
        [InlineData("ABC1234", "ABC1234")]
        [InlineData("ABC1D23", "ABC1D23")]
        [InlineData("abc-1d23", "ABC1D23")]
        public void CriarPlacaValida_NormalizaValor(string entrada, string esperado)
        {
            Placa placa = new(entrada);

            Assert.Equal(esperado, (string)placa);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("AB12345")]
        [InlineData("ABC12")]
        [InlineData("1234ABC")]
        public void CriarPlacaInvalida_LancaDomainException(string entrada)
        {
            Assert.Throws<DomainException>(() => new Placa(entrada));
        }
    }
}
