namespace DesignPatternsAPI.Patterns.Structural.Adapter
{
    // <summary>
    // Adapter Pattern: Allows incompatible interfaces to work together.
    // Use Case: A modern system expects IPaymentProcessor (JSON data), but we need to integrate 
    // a LegacyPaymentSystem that only accepts an old, proprietary XML format.
    // 
    // When to Use Adapter:
    // 1. Integrating Legacy Code: You have old code that works fine but its interface doesn't match the new code.
    // 2. 3rd-Party Libraries: You pull in an external library that doesn't match your app's domain models.
    // Instead of rewriting the library or polluting your codebase, you write an Adapter wrapper.
    // </summary>

    // 1. Target Interface (What our modern app expects and understands)
    public interface IPaymentProcessor
    {
        string ProcessPayment(string user, decimal amount);
    }

    // 2. Adaptee (The incompatible legacy system or 3rd party library)
    public class LegacyPaymentSystem
    {
        // This system expects XML formatting and uses completely different method signatures
        public string ExecuteTransaction(string xmlData)
        {
            // Simulating parsing XML and processing...
            return $"Legacy System Processed: [XML_RECEIVED] -> Success (Txn ID: {System.Guid.NewGuid().ToString().Substring(0,8)})";
        }
    }

    // 3. Adapter (The bridge between modern and legacy)
    public class PaymentProcessorAdapter : IPaymentProcessor
    {
        private readonly LegacyPaymentSystem _legacySystem;

        public PaymentProcessorAdapter(LegacyPaymentSystem legacySystem)
        {
            _legacySystem = legacySystem;
        }

        public string ProcessPayment(string user, decimal amount)
        {
            // The Adapter translates the modern request (user, amount) into the format the legacy system understands (XML)
            string xmlData = $"<transaction><user>{user}</user><amount>{amount}</amount></transaction>";
            
            // Delegate the work to the legacy system
            string legacyResponse = _legacySystem.ExecuteTransaction(xmlData);

            // The Adapter then translates the response back if needed.
            return legacyResponse + " | Adapted for modern UI.";
        }
    }
}
