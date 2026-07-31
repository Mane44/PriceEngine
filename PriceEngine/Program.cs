using System;
using System.Collections.Generic;
using ACA.PriceEngine;
using FixedPriceEngine;

class Program
{
    static void Main()
    {
        var input = new PriceInput
        {
            Lines = new List<BasketLine>
            {
                new BasketLine { Sku = "Item 1", Quantity = 5, UnitPrice = 100m },
                new BasketLine { Sku = "Item 2", Quantity = 10, UnitPrice = 50m }
            },
            LoyaltyTier = 2,
            CouponAmount = 50m,
            VatRate = 0.20m
        };

        var originalEngine = new PriceEngine();
        decimal originalResult = originalEngine.CalculatePayable(input);

        var fixedWrapper = new FixedPriceWrapper();
        decimal fixedResult = fixedWrapper.Calculate(input);

        Console.WriteLine($"Original Engine Result: {originalResult}");
        Console.WriteLine($"Fixed Wrapper Result: {fixedResult}");
    }
}