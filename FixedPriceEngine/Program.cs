using System;
using System.Reflection;
using ACA.PriceEngine;

namespace FixedPriceEngine
{
    public class FixedPriceWrapper
    {
        private readonly PriceEngine _engine;

        public FixedPriceWrapper()
        {
            _engine = new PriceEngine();
        }

        private T InvokePrivate<T>(string methodName, params object[] parameters)
        {
            MethodInfo? method = typeof(PriceEngine).GetMethod(
                methodName,
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static
            );

            if (method == null)
            {
                throw new MissingMethodException($"Method '{methodName}' was not found.");
            }

            object? result = method.Invoke(_engine, parameters);
            return (T)result!;
        }

        public decimal Calculate(PriceInput input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            decimal amount = InvokePrivate<decimal>("ComputeSubtotal", input.Lines);

            int totalUnits = InvokePrivate<int>("CountUnits", input.Lines);

            amount = InvokePrivate<decimal>("ApplyVolumeDiscount", amount, totalUnits);

            amount = InvokePrivate<decimal>("ApplyLoyaltyDiscount", amount, input.LoyaltyTier);

            amount = InvokePrivate<decimal>("ApplyCoupon", amount, input.CouponAmount);

            amount = InvokePrivate<decimal>("ApplyVat", amount, input.VatRate);

            amount = InvokePrivate<decimal>("RoundMoney", amount);

            return amount;
        }
    }
}