using System;

namespace Payments
{
    public sealed class CashPayment : Payment
    {
        public CashPayment(decimal amount, string currency)
            : base(amount, currency)
        {
        }

        protected override void DoProcess()
        {
            Console.WriteLine($"[CASH] Processed cash payment: {Amount} {Currency}");
        }
    }
}
