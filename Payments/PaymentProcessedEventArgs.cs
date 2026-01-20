using System;

namespace Payments
{
    public sealed class PaymentProcessedEventArgs : EventArgs
    {
        public PaymentProcessedEventArgs(Payment payment, DateTime processedUtc)
        {
            Payment = payment ?? throw new ArgumentNullException(nameof(payment));
            ProcessedUtc = processedUtc;
        }

        public Payment Payment { get; }
        public DateTime ProcessedUtc { get; }
    }
}
