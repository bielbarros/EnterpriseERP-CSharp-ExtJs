using Kripton.Erp.Modules.Clients.Domain.Validators;
using Xunit;

namespace Clients.Tests
{
    public class InscricaoEstadualTests
    {
        [Theory]
        [InlineData("110042490114", "SP", true)]
        [InlineData("0623079040081", "MG", true)]
        [InlineData("1234567890", "PR", true)]
        [InlineData("12345678", "RJ", true)]
        [InlineData("1234567890", "RS", true)]
        [InlineData("12345678", "BA", true)]
        [InlineData("12345678901234", "PE", true)]
        [InlineData("12345678901", "MT", true)]
        [InlineData("123456789", "PA", true)]
        // invalid cases
        [InlineData("123", "SP", false)]
        [InlineData("123456", "MG", false)]
        [InlineData("", "RJ", false)]
        [InlineData("abcdefghijkl", "PR", false)]
        public void IsValid_ReturnsExpected(string ie, string state, bool expected)
        {
            var result = InscricaoEstadualValidator.IsValid(ie, state);
            Assert.Equal(expected, result);
        }
    }
}

