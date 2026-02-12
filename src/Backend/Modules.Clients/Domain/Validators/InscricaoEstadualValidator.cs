using System.Text.RegularExpressions;

namespace Kripton.Erp.Modules.Clients.Domain.Validators
{
    public static class InscricaoEstadualValidator
    {
        // Implementações simplificadas por estado; cobrir apenas alguns exemplos comuns.
        public static bool IsValid(string ie, string? state)
        {
            if (string.IsNullOrWhiteSpace(ie)) return false;
            var digits = System.String.Concat(System.Linq.Enumerable.Where(ie, char.IsDigit));
            if (string.IsNullOrWhiteSpace(state)) state = state ?? "";
            state = state?.Trim().ToUpperInvariant();

            return state switch
            {
                "SP" => ValidateSP(digits),
                "MG" => ValidateMG(digits),
                _ => digits.Length >= 3 && digits.Length <= 14 // fallback permissivo
            };
        }

        private static bool ValidateSP(string digits)
        {
            // SP IE has 12 digits or 13 for rural producers; simplified: 12 digits
            return Regex.IsMatch(digits, @"^\d{12}$");
        }

        private static bool ValidateMG(string digits)
        {
            // MG IE validation is complex; simplified: 13 digits
            return Regex.IsMatch(digits, @"^\d{13}$");
        }
    }
}

