using Gym.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Tests.ValueObjects
{
    public class DateRangeTests
    {
        [Theory]
        [InlineData("2024-12-31", "2024-01-01")] // End date before start date
        [InlineData("2025-01-10", "2025-01-09")]

        public void CriarIntervalo_ComDataFinalMenorQueInicial_DeveLancarExcecao(string start, string end)
        {
            var startDate = DateTime.Parse(start);
            var endDate = DateTime.Parse(end);

            Assert.Throws<ArgumentException>(() => new DateRange(startDate, endDate));
        }

        [Fact]
        public void CriarIntevalo_ComDatasValidas_DeveCalcularDiasCorretamente()
        {
            var start = new DateTime(2025, 01, 01);
            var end = new DateTime(2025, 01, 11);

            var range = new DateRange(start, end);

            Assert.Equal(10, range.TotalDays);
        }
    }
}
