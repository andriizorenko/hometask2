using System;

namespace Payments
{
    public abstract class Payment
    {
        private readonly decimal _amount;
        private readonly string _currency;

        protected Payment(decimal amount, string currency)
        {
            _amount = amount;
            _currency = currency ?? string.Empty;

            CreatedUtc = DateTime.UtcNow;
            ProcessedUtc = null;
        }

        public decimal Amount => _amount;
        public string Currency => _currency;
        public DateTime CreatedUtc { get; }
        public DateTime? ProcessedUtc { get; private set; }

        public event EventHandler<PaymentProcessedEventArgs>? Processed;

        // NVI: NOT virtual
        public void Process()
        {
            ValidateInvariants();

            if (ProcessedUtc is not null)
                throw new InvalidOperationException("Payment has already been processed.");

            OnBeforeProcess();
            DoProcess();
            OnAfterProcess();

            OnProcessed(new PaymentProcessedEventArgs(this, ProcessedUtc!.Value));
        }

        protected virtual void OnBeforeProcess()
        {
            // default: no-op
        }

        protected abstract void DoProcess();

        protected virtual void OnAfterProcess()
        {
            // default: sets ProcessedUtc
            this.ProcessedUtc = DateTime.UtcNow;
        }

        protected virtual void OnProcessed(PaymentProcessedEventArgs e)
        {
            Processed?.Invoke(this, e);
        }

        protected void ValidateInvariants()
        {
            if (Amount <= 0m)
                throw new ArgumentOutOfRangeException(nameof(Amount), "Amount must be > 0.");

            if (string.IsNullOrWhiteSpace(Currency))
                throw new ArgumentException("Currency must not be empty.", nameof(Currency));
        }
    }
}
