using Kripton.Erp.Modules.Companies.Domain.ValueObjects;
using Xunit;

namespace Companies.Tests
{
    public class CnpjTests
    {
        [Theory]
        [InlineData("11.222.333/0001-81", true)]
        [InlineData("11222333000181", true)]
        [InlineData("00.000.000/0000-00", false)]
        [InlineData("123", false)]
        public void IsValid_ReturnsExpected(string cnpj, bool expected)
        {
            var result = Cnpj.IsValid(cnpj);
            Assert.Equal(expected, result);
        }
    }
}

