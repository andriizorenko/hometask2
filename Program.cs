using System;
using System.Collections.Generic;
using Payments;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("=== Demo: Process payments polymorphically ===");

        var payments = new List<Payment>
        {
            new CashPayment(100m, "UAH"),
            new CardPayment(250m, "USD", "4111 **** **** 1111"),
            new CryptoPayment(0.01m, "BTC", "0xABCDEF123456")
        };

        ProcessAll(payments);

        Console.WriteLine();
        Console.WriteLine("=== Demo: Refund only refundable (no if / no type checks) ===");

        var refundables = new List<IRefundable>
        {
            (IRefundable)payments[1]
        };

        RefundAll(refundables, 50m);

        Console.WriteLine();
        Console.WriteLine("=== Small checks ===");

        // 1) Invalid data
        TryExpectException(() => new CashPayment(0m, "UAH"), "Amount <= 0 should throw");
        TryExpectException(() => new CashPayment(10m, "   "), "Empty currency should throw");

        // 2) ProcessedUtc should be set in OnAfterProcess
        var p = new CashPayment(1m, "USD");
        Console.WriteLine($"Before process: ProcessedUtc={p.ProcessedUtc?.ToString() ?? "null"}");
        p.Process();
        Console.WriteLine($"After process:  ProcessedUtc={p.ProcessedUtc?.ToString("O") ?? "null"}");

        // 3) Refund is unavailable for non-refundable payments via typing
        // This would NOT compile:
        // payments[0].Refund(1m);

        Console.WriteLine("Done.");
    }

    // Polymorphic client code: no if (x is CardPayment)
    private static void ProcessAll(IEnumerable<Payment> payments)
    {
        foreach (var payment in payments)
        {
            payment.Processed += OnPaymentProcessed;
            payment.Process();
            payment.Processed -= OnPaymentProcessed;
        }
    }

    private static void OnPaymentProcessed(object? sender, PaymentProcessedEventArgs e)
    {
        Console.WriteLine($"[EVENT] Processed: {e.Payment.GetType().Name}, at {e.ProcessedUtc:O}");
    }

    private static void RefundAll(IEnumerable<IRefundable> refundables, decimal amount)
    {
        foreach (var r in refundables)
        {
            r.Refund(amount);
        }
    }

    private static void TryExpectException(Action action, string label)
    {
        try
        {
            action();
            Console.WriteLine($"[FAIL] {label} (no exception)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[OK]   {label} -> {ex.GetType().Name}: {ex.Message}");
        }
    }
}
