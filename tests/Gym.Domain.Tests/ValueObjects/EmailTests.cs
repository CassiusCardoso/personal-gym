using Gym.Domain.ValueObjects;
using Xunit;

namespace Gym.Domain.Tests.ValueObjects
{
    public class EmailTests
    {
        [Theory]
        [InlineData("email_invalido")]
        [InlineData("email@invalido")]
        [InlineData("@semusuario.com")]
        [InlineData("")]
        public void CriarEmail_ComFormatoInvalido_DeveLancarExcecao(string emailInvalido)
        {
            // Act e Assert
            Assert.Throws<ArgumentException>(() => new Email(emailInvalido));
        }

        [Fact]
        public void CriarEmail_ComFormatoValido_DeveFuncionar()
        {
            // Arrange
            var emailValido = "contato@academia.com";

            // Act
            var email = new Email(emailValido);

            // Assert
            Assert.Equal(emailValido, email.Address);
        }
    }
}
