using System;

namespace Payments
{
    public sealed class CryptoPayment : Payment
    {
        public CryptoPayment(decimal amount, string currency, string txHash)
            : base(amount, currency)
        {
            TxHash = string.IsNullOrWhiteSpace(txHash)
                ? throw new ArgumentException("TxHash must not be empty.", nameof(txHash))
                : txHash;
        }

        public string TxHash { get; }

        protected override void DoProcess()
        {
            Console.WriteLine($"[CRYPTO] Recorded crypto payment: {Amount} {Currency}, tx={TxHash}");
        }
    }
}
