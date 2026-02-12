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
            if (string.IsNullOrWhiteSpace(state)) state = "";
            state = state.Trim().ToUpperInvariant();

            // Patterns based on official IE formats (simplified: length & basic regex).
            // For states with algorithmic validation (e.g., SP, MG, RS) a deeper algorithm could be implemented.
            return state switch
            {
                "AC" => Regex.IsMatch(digits, @"^\d{13}$"),
                "AL" => Regex.IsMatch(digits, @"^\d{9}$"),
                "AP" => Regex.IsMatch(digits, @"^\d{9}$"),
                "AM" => Regex.IsMatch(digits, @"^\d{9}$"),
                "BA" => Regex.IsMatch(digits, @"^\d{8}$"),
                "CE" => Regex.IsMatch(digits, @"^\d{9}$"),
                "DF" => Regex.IsMatch(digits, @"^\d{13}$"),
                "ES" => Regex.IsMatch(digits, @"^\d{9}$"),
                "GO" => Regex.IsMatch(digits, @"^\d{9}$"),
                "MA" => Regex.IsMatch(digits, @"^\d{13}$"),
                "MT" => Regex.IsMatch(digits, @"^\d{11}$"),
                "MS" => Regex.IsMatch(digits, @"^\d{13}$"),
                "MG" => Regex.IsMatch(digits, @"^\d{13}$"), // MG official algorithm omitted (length check)
                "PA" => Regex.IsMatch(digits, @"^\d{9}$"),
                "PB" => Regex.IsMatch(digits, @"^\d{9}$"),
                "PR" => Regex.IsMatch(digits, @"^\d{10}$"),
                "PE" => Regex.IsMatch(digits, @"^\d{14}$"),
                "PI" => Regex.IsMatch(digits, @"^\d{9}$"),
                "RJ" => Regex.IsMatch(digits, @"^\d{8}$"),
                "RN" => Regex.IsMatch(digits, @"^\d{9}$"),
                "RS" => Regex.IsMatch(digits, @"^\d{10}$"),
                "RO" => Regex.IsMatch(digits, @"^\d{14}$"),
                "RR" => Regex.IsMatch(digits, @"^\d{9}$"),
                "SC" => Regex.IsMatch(digits, @"^\d{9}$"),
                "SP" => Regex.IsMatch(digits, @"^\d{12}$") || Regex.IsMatch(digits, @"^\d{13}$"),
                "SE" => Regex.IsMatch(digits, @"^\d{9}$"),
                "TO" => Regex.IsMatch(digits, @"^\d{11}$"),
                // Fallback permissivo: entre 3 e 14 dígitos
                _ => digits.Length >= 3 && digits.Length <= 14
            };
        }
    }
}

