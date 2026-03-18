using System.Threading.Tasks;

namespace DesignPatternsAPI.Patterns.Structural.Facade
{
    // <summary>
    // Facade Pattern: Provides a unified, higher-level interface to a set of interfaces in a subsystem.
    // 
    // Use Case: An E-Commerce "PlaceOrder" method. Placing an order requires talking to Inventory, 
    // Payment, and Shipping services. The Facade orchestrates all these complex interactions behind one simple method.
    //
    // When to Use Facade:
    // 1. Complex Subsystems: When you have a complex system with many moving parts and you want to provide a simple default entry point for most clients.
    // 2. Decoupling: When you want to decouple clients from the complex subsystem components.
    // </summary>

    // --- Complex Subsystem Classes --- //
    
    public class InventoryService
    {
        public bool CheckStock(string productId)
        {
            // Simulating DB check
            return true; // We always pretend there is stock for the demo
        }

        public void ReserveProduct(string productId)
        {
            // Pretend to decrement inventory count...
        }
    }

    public class PaymentGateway
    {
        public bool ProcessCreditCard(string cardNumber, decimal amount)
        {
            // Simulating Stripe/PayPal API call
            return true; // Payment succeeds
        }
    }

    public class ShippingService
    {
        public string CreateShippingLabel(string address)
        {
            // Simulating Fedex/UPS API call
            return $"TRK-{System.Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }

    // --- Facade --- //

    public class OrderFulfillmentFacade
    {
        private readonly InventoryService _inventory;
        private readonly PaymentGateway _payment;
        private readonly ShippingService _shipping;

        public OrderFulfillmentFacade()
        {
            // In a real DI-injected app, these would be passed in the constructor
            _inventory = new InventoryService();
            _payment = new PaymentGateway();
            _shipping = new ShippingService();
        }

        public OrderResult PlaceOrder(string productId, decimal amount, string cardNumber, string address)
        {
            // Step 1: Check Inventory
            if (!_inventory.CheckStock(productId))
            {
                return new OrderResult { Success = false, Message = "Item out of stock." };
            }

            // Step 2: Process Payment
            if (!_payment.ProcessCreditCard(cardNumber, amount))
            {
                return new OrderResult { Success = false, Message = "Payment failed." };
            }

            // Step 3: Reserve Product
            _inventory.ReserveProduct(productId);

            // Step 4: Dispatch Shipping
            string trackingNumber = _shipping.CreateShippingLabel(address);

            return new OrderResult 
            { 
                Success = true, 
                Message = $"Order processed successfully! Tracking Number: {trackingNumber}" 
            };
        }
    }

    // Client DTO
    public class OrderResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
