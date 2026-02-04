using Gym.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Tests.ValueObjects
{
    public class PhoneNumberTests
    {
        [Theory]
        [InlineData("1234567")] // Too short
        [InlineData("123456789012")]      // Longo demais (12 dígitos)
        [InlineData("phone123")] // Invalid characters
        [InlineData("")]
        [InlineData("11a987716723")]

        public void CriarTelefone_ComFormatoInvalido_DeveLancarExcecao(string numeroInvalido)
        {
            Assert.Throws<ArgumentException>(() => new PhoneNumber(numeroInvalido));
        }

        [Theory]
        [InlineData("11999998888")] // Celular com 11 dígitos
        [InlineData("1140028922")]  // Fixo com 10 dígitos
        public void CriarTelefone_ComFormatoValido_DeveFuncionar(string numeroValido)
        {
            // Act
            var telefone = new PhoneNumber(numeroValido);
            // Assert
            Assert.Equal(numeroValido, telefone.Number);
        }
    }
}
