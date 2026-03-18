namespace DesignPatternsAPI.Patterns.Behavioral.Strategy
{
    // <summary>
    // Strategy Pattern: Defines a family of algorithms, encapsulates each one, and makes them interchangeable.
    // Strategy lets the algorithm vary independently from clients that use it.
    // 
    // Use Case: An E-Commerce checkout cart that allows users to pay via Credit Card, PayPal, or Crypto.
    // The Checkout process is always the same, but the "Strategy" for processing money changes at runtime.
    //
    // When to Use:
    // 1. Open/Closed Principle: When you have many variations of an algorithm (like sorting or routing) and want to avoid massive if-else/switch statements.
    // 2. Runtime Swapping: When you want the user or system to change behaviors dynamically.
    // </summary>

    // 1. The Strategy Interface
    public interface IPaymentStrategy
    {
        string Pay(decimal amount);
    }

    // 2. Concrete Strategy A
    public class CreditCardPayment : IPaymentStrategy
    {
        private readonly string _cardNumber;
        public CreditCardPayment(string cardNumber) => _cardNumber = cardNumber;

        public string Pay(decimal amount)
        {
            return $"Paid ${amount} using Credit Card ending in {_cardNumber.Substring(_cardNumber.Length - 4)}.";
        }
    }

    // 3. Concrete Strategy B
    public class PayPalPayment : IPaymentStrategy
    {
        private readonly string _email;
        public PayPalPayment(string email) => _email = email;

        public string Pay(decimal amount)
        {
            return $"Paid ${amount} using PayPal account ({_email}).";
        }
    }

    // 4. Concrete Strategy C
    public class CryptoPayment : IPaymentStrategy
    {
        private readonly string _walletAddress;
        public CryptoPayment(string walletAddress) => _walletAddress = walletAddress;

        public string Pay(decimal amount)
        {
            return $"Paid ${amount} using Crypto Wallet ({_walletAddress.Substring(0, 8)}...).";
        }
    }

    // 5. The Context (The client that utilizes the strategy)
    public class ShoppingCart
    {
        private IPaymentStrategy _paymentStrategy;

        // Strategy can be injected via constructor or a setter
        public void SetPaymentStrategy(IPaymentStrategy strategy)
        {
            _paymentStrategy = strategy;
        }

        public string Checkout(decimal totalAmount)
        {
            if (_paymentStrategy == null)
            {
                return "Error: Payment strategy not set!";
            }

            // The cart doesn't care HOW it's paid, it just calls Pay() on the interface
            return _paymentStrategy.Pay(totalAmount);
        }
    }
}
