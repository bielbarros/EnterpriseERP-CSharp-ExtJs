using System.Linq;

namespace Kripton.Erp.Modules.Companies.Domain.ValueObjects
{
    public static class Cnpj
    {
        public static bool IsValid(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj)) return false;
            var digits = new string(cnpj.Where(char.IsDigit).ToArray());
            if (digits.Length != 14) return false;
            if (digits.All(c => c == digits[0])) return false;

            int[] multiplicator1 = {5,4,3,2,9,8,7,6,5,4,3,2};
            int[] multiplicator2 = {6,5,4,3,2,9,8,7,6,5,4,3,2};

            string temp = digits.Substring(0, 12);
            int sum = 0;
            for (int i = 0; i < 12; i++)
                sum += int.Parse(temp[i].ToString()) * multiplicator1[i];

            int remainder = sum % 11;
            int digit = remainder < 2 ? 0 : 11 - remainder;
            temp += digit;

            sum = 0;
            for (int i = 0; i < 13; i++)
                sum += int.Parse(temp[i].ToString()) * multiplicator2[i];

            remainder = sum % 11;
            digit = remainder < 2 ? 0 : 11 - remainder;
            return digits.EndsWith(digit.ToString());
        }
    }
}

