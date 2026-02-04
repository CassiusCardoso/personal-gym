using Gym.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Tests.ValueObjects
{
    public class MoneyTests
    {
        [Theory]
        [InlineData(-10.00)]

        public void CriarMoney_ComValorInvalido_DeveLancarExcecao(decimal valor)
        {
            Assert.Throws<ArgumentException>(() => new Money(valor));
        }

        [Fact]
        public void CriarMoney_ComValorValido_DeveFuncionar()
        {
            // Arrange
            var valorValido = 100.00m;
            // Act
            var money = new Money(valorValido);
            // Assert
            Assert.Equal(valorValido, money.Amount);
        }
    }
}
