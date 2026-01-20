using System;

namespace Payments
{
    public sealed class CardPayment : Payment, IRefundable
    {
        private decimal _refundedTotal;

        public CardPayment(decimal amount, string currency, string cardMasked)
            : base(amount, currency)
        {
            CardMasked = string.IsNullOrWhiteSpace(cardMasked)
                ? throw new ArgumentException("CardMasked must not be empty.", nameof(cardMasked))
                : cardMasked;

            AuthCode = null;
            _refundedTotal = 0m;
        }

        public string CardMasked { get; }
        public string? AuthCode { get; private set; }

        protected override void DoProcess()
        {
            AuthCode = $"AUTH-{Guid.NewGuid():N}"[..12].ToUpperInvariant();
            Console.WriteLine($"[CARD] Authorized {Amount} {Currency} on {CardMasked}, auth={AuthCode}");
        }

        public void Refund(decimal amount)
        {
            if (ProcessedUtc is null)
                throw new InvalidOperationException("Cannot refund an unprocessed payment.");

            if (amount <= 0m)
                throw new ArgumentOutOfRangeException(nameof(amount), "Refund amount must be > 0.");

            var available = Amount - _refundedTotal;
            if (amount > available)
                throw new InvalidOperationException($"Refund exceeds paid amount. Available to refund: {available}.");

            _refundedTotal += amount;

            Console.WriteLine($"[CARD] Refunded {amount} {Currency} to {CardMasked}. Total refunded={_refundedTotal}");
        }
    }
}
