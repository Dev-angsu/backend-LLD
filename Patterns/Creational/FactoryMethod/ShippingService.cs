namespace DesignPatternsAPI.Patterns.Creational.FactoryMethod
{
    // <summary>
    /// Factory Method Pattern: Defines an interface for creating an object, but let subclasses decide which class to instantiate.
    /// Use Case: Shipping Service where the type of shipping determines the cost calculation differently.
//     The Factory Method is a creational design pattern used when you want to provide an interface for creating objects in a superclass, but allow subclasses to alter the type of objects that will be created.

// Think of it as a "Contract for Construction." The parent class says, "I need a product," and the child classes decide "exactly which product" to build.

// When to Use the Factory Method
// 1. When the exact type of object is unknown beforehand
// If your code needs to work with various types of objects that share a common interface, but you don't know which specific one you'll need until the app is actually running (runtime).

// Example: A logistics app that handles both Truck and Ship transport. You define a createTransport() method, and depending on the input, it returns either a truck or a ship.

// 2. When you want to decouple object creation from its use
// This is the "Clean Code" reason. If you use the new keyword everywhere (e.g., new SQLDatabase()), your code becomes tightly coupled to that specific class. If you switch to MongoDB later, you have to change your code in 50 places.

// Factory Solution: You call databaseFactory.getDatabase(), and only the Factory knows which one it’s handing out.

// 3. To provide a "Hook" for library or framework users
// If you are building a framework (like a UI library), you can allow users to extend your components.

// Example: A Button class in a framework might have a createIcon() factory method. A developer using your library can subclass Button and override createIcon() to return a "Star" instead of a "Square" without changing your original code.

// 4. When managing complex object lifecycles
// If creating an object requires a lot of setup (database calls, configuration loading, or security checks), putting all that logic in a constructor makes the class messy. A Factory method centralizes this "heavy lifting."
    
    // </summary>
    
    // 1. Product Interface
    public interface IShippingProvider
    {
        string GetShippingMethod();
        decimal CalculateCost(decimal weight);
    }

    // 2. Concrete Product - Standard Shipping
    public class StandardShippingProvider : IShippingProvider
    {
        public string GetShippingMethod() => "Standard Deliver (3-5 Business Days)";
        
        public decimal CalculateCost(decimal weight)
        {
            return weight * 1.5m; // Base calculation for standard shipping
        }
    }

    // 3. Concrete Product - Express Shipping
    public class ExpressShippingProvider : IShippingProvider
    {
        public string GetShippingMethod() => "Express Delivery (1 Business Day)";

        public decimal CalculateCost(decimal weight)
        {
            return (weight * 3.0m) + 15m; // Express has higher multiplier and base fee
        }
    }

    // 4. Creator Class
    public abstract class ShippingProviderFactory
    {
        // The Factory Method
        public abstract IShippingProvider CreateShippingProvider();

        // Optional: Some common business logic that uses the product
        public ShippingQuote GetQuote(decimal weight)
        {
            var provider = CreateShippingProvider();
            return new ShippingQuote
            {
                Method = provider.GetShippingMethod(),
                Cost = provider.CalculateCost(weight)
            };
        }
    }

    public class ShippingQuote
    {
        public string Method { get; set; } = string.Empty;
        public decimal Cost { get; set; }
    }

    // 5. Concrete Creators
    public class StandardShippingFactory : ShippingProviderFactory
    {
        public override IShippingProvider CreateShippingProvider()
        {
            return new StandardShippingProvider();
        }
    }

    public class ExpressShippingFactory : ShippingProviderFactory
    {
        public override IShippingProvider CreateShippingProvider()
        {
            return new ExpressShippingProvider();
        }
    }
}
