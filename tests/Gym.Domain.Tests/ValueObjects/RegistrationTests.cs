using Gym.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Tests.ValueObjects
{
    public class RegistrationTests
    {
        [Theory]
        [InlineData("GYM-XXXXXXXXXXX")]
        [InlineData("ABC-12345678901")] // prefixo errado
        [InlineData("GYM-12345")] // curto
        [InlineData("GYM-123456789012")] // longo
        [InlineData("")]
        public void CriarRegistro_ComFormato_Invalido_DeveLancarExcecao(string registroInvalido)
        {
            Assert.Throws<ArgumentException>(() => new Registration(registroInvalido));
        }

        [Fact] 
        public void CriarRegistro_ComFormatoValido_DeveFuncionar()
        {
            // Arrange
            var registroValido = "GYM-12345678901";

            // Act
            var registro = new Registration(registroValido);

            // Assert
            Assert.Equal(registroValido, registro.SerialNumber);
        }
    }
}
