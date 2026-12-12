using Domain.Exceptions;
using Domain.ValueObjects;

namespace Domain.Tests.ValueObjects
{
    public class EmailTests
    {
        [Fact]
        public void CriarEmailValido_NormalizaParaMinusculas()
        {
            Email email = new("  Contato@Exemplo.COM.br ");

            Assert.Equal("contato@exemplo.com.br", email.Valor);
        }

        [Theory]
        [InlineData("")]
        [InlineData("sem-arroba")]
        [InlineData("a@b")]
        [InlineData("@exemplo.com")]
        public void CriarEmailInvalido_LancaDomainException(string entrada)
        {
            Assert.Throws<DomainException>(() => new Email(entrada));
        }
    }
}
