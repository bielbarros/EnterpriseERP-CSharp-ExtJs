using System;

namespace Kripton.Erp.Modules.Products.Application.Services
{
    public static class PriceCalculationService
    {
        // Given cost and marginPercent (0-100) calculate price:
        public static decimal CalculatePriceFromMargin(decimal cost, decimal marginPercent)
        {
            if (marginPercent >= 100) throw new ArgumentException("Margin must be less than 100%");
            var margin = marginPercent / 100m;
            if (margin >= 1m) throw new ArgumentException("Invalid margin.");
            if (margin == 0) return cost;
            // price = cost / (1 - margin)
            return Math.Round(cost / (1m - margin), 2);
        }

        // Given cost and price calculate margin percent (0-100)
        public static decimal CalculateMarginPercent(decimal cost, decimal price)
        {
            if (price == 0) return 0;
            var margin = (price - cost) / price;
            return Math.Round(margin * 100m, 2);
        }
    }
}

