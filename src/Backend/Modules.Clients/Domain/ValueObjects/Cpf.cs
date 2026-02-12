using System.Linq;

namespace Kripton.Erp.Modules.Clients.Domain.ValueObjects
{
    public static class Cpf
    {
        public static bool IsValid(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf)) return false;
            var digits = new string(cpf.Where(char.IsDigit).ToArray());
            if (digits.Length != 11) return false;
            if (digits.All(c => c == digits[0])) return false;

            int[] mult1 = {10,9,8,7,6,5,4,3,2};
            int[] mult2 = {11,10,9,8,7,6,5,4,3,2};

            string temp = digits.Substring(0,9);
            int sum = 0;
            for (int i = 0; i < 9; i++) sum += int.Parse(temp[i].ToString()) * mult1[i];
            int rem = sum % 11;
            int dig1 = rem < 2 ? 0 : 11 - rem;
            temp += dig1;

            sum = 0;
            for (int i = 0; i < 10; i++) sum += int.Parse(temp[i].ToString()) * mult2[i];
            rem = sum % 11;
            int dig2 = rem < 2 ? 0 : 11 - rem;

            return digits.EndsWith(dig1.ToString() + dig2.ToString());
        }
    }
}

