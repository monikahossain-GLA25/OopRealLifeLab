using System;
using System.Collections.Generic;
public abstract class PaymentMethod
{
    public decimal amount { get; set; }
    public abstract void ProcessPayment(decimal amount);

    protected PaymentMethod(decimal amount)
    {
        this.amount = amount;
    }
    // Common implementation
    public void PrintReceipt()
    {
        Console.WriteLine($"Receipt Amount: {amount}");
    }
}
public class CashPayment : PaymentMethod
{
    public CashPayment(decimal amount) : base(amount)
    {
    }
    public override void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Processing cash payment of {amount}");
    }
}
public class CardPayment : PaymentMethod
{
    public string CardNumber { get; set; }
    public CardPayment(decimal amount, string cardNumber) : base(amount)
    {
        CardNumber = cardNumber;
    }
    public override void ProcessPayment(decimal amount)
    {
        Console.WriteLine($"Processing card payment of {amount} using card number {CardNumber}");
    }
}
public class TEST
{
    public static void Main(string[] args)
    {
        PaymentMethod cashPayment = new CashPayment(100);
        cashPayment.ProcessPayment(100);
        cashPayment.PrintReceipt();
        PaymentMethod cardPayment = new CardPayment(200, "1234-5678-9012-3456");
        cardPayment.ProcessPayment(200);
        cardPayment.PrintReceipt();


        List<PaymentMethod> payments = new List<PaymentMethod>
        {
            new CashPayment(509099m),
            new CardPayment(150930494m, "9876-5432-1098-7654"),
            new CardPayment(300930494m, "5678-9012-3456-7890"),
            new CardPayment(8503394m, "Invaid Account")
        };
        foreach (var item in payments)
        {
            item.ProcessPayment(item.amount);
            item.PrintReceipt();
        }



    }

}

