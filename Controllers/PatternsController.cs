using Microsoft.AspNetCore.Mvc;
// Creational Patterns
using DesignPatternsAPI.Patterns.Creational.Singleton;
using DesignPatternsAPI.Patterns.Creational.FactoryMethod;
using DesignPatternsAPI.Patterns.Creational.AbstractFactory;
using DesignPatternsAPI.Patterns.Creational.Builder;
using DesignPatternsAPI.Patterns.Creational.Prototype;

// Structural Patterns
using DesignPatternsAPI.Patterns.Structural.Adapter;
using DesignPatternsAPI.Patterns.Structural.Bridge;
using DesignPatternsAPI.Patterns.Structural.Composite;
using DesignPatternsAPI.Patterns.Structural.Decorator;
using DesignPatternsAPI.Patterns.Structural.Facade;

// Behavioral Patterns
using DesignPatternsAPI.Patterns.Behavioral.Observer;
using DesignPatternsAPI.Patterns.Behavioral.Strategy;
using DesignPatternsAPI.Patterns.Behavioral.State;
using DesignPatternsAPI.Patterns.Behavioral.Command;
using DesignPatternsAPI.Patterns.Behavioral.ChainOfResponsibility;
using DesignPatternsAPI.Patterns.Behavioral.Iterator;
using DesignPatternsAPI.Patterns.Others.DependencyInjection;

namespace DesignPatternsAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatternsController : ControllerBase
    {
        private readonly ILoggerService _diLogger;
        private readonly TransientService _transient;
        private readonly ScopedService _scoped;
        private readonly SingletonService _singleton;

        // --- CONSTRUCTOR INJECTION ---
        // The DI container automatically resolves these dependencies
        public PatternsController(
            ILoggerService diLogger, 
            TransientService transient,
            ScopedService scoped,
            SingletonService singleton)
        {
            _diLogger = diLogger;
            _transient = transient;
            _scoped = scoped;
            _singleton = singleton;
        }
        // 1. Singleton Example
        [HttpGet("singleton")]
        public IActionResult GetSingletonConfig()
        {
            var config = DesignPatternsAPI.Patterns.Creational.Singleton.ConfigurationManager.Instance;
            return Ok(new
            {
                AppName = config.AppName,
                Version = config.Version,
                Environment = config.Environment,
                Message = "This instance is fetched using ConfigurationManager.Instance. It guarantees a single instance globally."
            });
        }

        // 2. Factory Method Example
        [HttpGet("factory-method")]
        public IActionResult GetShippingQuote([FromQuery] string method, [FromQuery] decimal weight)
        {
            ShippingProviderFactory factory;

            if (method.ToLower() == "express")
                factory = new ExpressShippingFactory();
            else
                factory = new StandardShippingFactory();

            var quote = factory.GetQuote(weight);
            return Ok(new 
            { 
                quote.Method, 
                quote.Cost,
                Message = $"Factory Method decided to instantiate a {(method.ToLower() == "express" ? "ExpressShippingProvider" : "StandardShippingProvider")} class based on your 'method' input."
            });
        }

        // 3. Abstract Factory Example
        [HttpGet("abstract-factory")]
        public IActionResult GetUITheme([FromQuery] string os)
        {
            IUIFactory uiFactory;

            if (os.ToLower() == "mac")
                uiFactory = new MacUIFactory();
            else
                uiFactory = new WindowsUIFactory();

            var button = uiFactory.CreateButton();
            var checkbox = uiFactory.CreateCheckbox();

            return Ok(new UIThemeResponse
            {
                ThemeName = os.ToUpper() + " Theme",
                ButtonHtml = button.Render(),
                ButtonAction = button.HandleClick(),
                CheckboxHtml = checkbox.Render()
            });
        }

        // 4. Builder Example
        [HttpGet("builder")]
        public IActionResult GetBuiltComputer([FromQuery] string type)
        {
            IComputerBuilder builder;

            if (type.ToLower() == "gaming")
            {
                // To build a gaming PC, we use the GamingComputerBuilder
                builder = new GamingComputerBuilder();
            }
            else
            {
                // To build a standard office PC, we use the OfficeComputerBuilder
                builder = new OfficeComputerBuilder();
            }

            // We let the Director dictate the build sequence
            var director = new ComputerDirector(builder);
            director.BuildStandardComputer();

            // Then retrieve the finalized object
            var computer = builder.GetComputer();

            return Ok(new 
            {
                computer,
                Message = "Builder constructed the complex Computer object step by step."
            });
        }

        // 5. Prototype Example
        [HttpGet("prototype")]
        public IActionResult CloneDocument([FromQuery] string clientName)
        {
            // Initializing the "expensive" or "base" template once
            var baseTemplate = new ContractDocument
            {
                Title = "Standard Employment Contract 2026",
                ContractValue = 50000.00m
            };

            // Now clone it, creating a deep copy
            var clientSpecificDocument = (ContractDocument)baseTemplate.Clone();
            
            // Customize the cloned document
            clientSpecificDocument.ClientSignatory.Name = clientName;
            clientSpecificDocument.ClientSignatory.SignedDate = System.DateTime.Now;
            
            // We simulate that modifying the clone does not modify the base prototype!
            return Ok(new 
            {
                OriginalTemplateSignatory = baseTemplate.ClientSignatory.Name ?? "No name set", 
                ClonedDocumentSignatory = clientSpecificDocument.ClientSignatory.Name,
                OriginalDocumentTitle = baseTemplate.Title,
                ClonedDocumentTitle = clientSpecificDocument.Title,
                Message = "Successfully cloned the base contract! Observe that the original template was not mutated."
            });
        }

        // --- Structural Patterns --- //

        // 6. Adapter Example
        [HttpGet("adapter")]
        public IActionResult GetAdaptedPayment([FromQuery] string user, [FromQuery] decimal amount)
        {
            var legacySys = new LegacyPaymentSystem();
            IPaymentProcessor paymentProcessor = new PaymentProcessorAdapter(legacySys);

            string result = paymentProcessor.ProcessPayment(user, amount);
            return Ok(new 
            {
                Status = result,
                Message = "Adapter successfully wrapped the legacy XML-based payment system into the modern IPaymentProcessor interface."
            });
        }

        // 7. Bridge Example
        [HttpGet("bridge")]
        public IActionResult SendBridgedMessage([FromQuery] string type, [FromQuery] string medium)
        {
            IMessageSender sender = medium.ToLower() == "sms" ? new SmsSender() : new EmailSender();
            Message message;

            if (type.ToLower() == "alert")
                message = new AlertMessage(sender, "Server Down!");
            else
                message = new PromotionalMessage(sender, "50% Off Everything!");

            string result = message.Send();

            return Ok(new
            {
                Result = result,
                Message = $"Bridge kept the message type ({type}) and sender method ({medium}) perfectly independent!"
            });
        }

        // 8. Composite Example
        [HttpGet("composite")]
        public IActionResult GetCompanyStructure()
        {
            // Building the Tree
            var dev1 = new Employee("Alice (Dev)", 80000);
            var dev2 = new Employee("Bob (Dev)", 75000);
            var hr1 = new Employee("Charlie (HR)", 60000);

            var engineeringManager = new Manager("Diana (Eng Manager)", 120000);
            engineeringManager.AddSubordinate(dev1);
            engineeringManager.AddSubordinate(dev2);

            var ceo = new Manager("Eve (CEO)", 200000);
            ceo.AddSubordinate(engineeringManager);
            ceo.AddSubordinate(hr1);

            // Treat CEO (Composite) identically to an Employee (Leaf) regarding GetSalary
            return Ok(new
            {
                TotalPayroll = ceo.GetSalary(),
                Structure = ceo.DisplayStructure(),
                Message = "Composite allows recursive operations over the entire tree by calling a single method on the root!"
            });
        }

        // 9. Decorator Example
        [HttpGet("decorator")]
        public IActionResult GetDecoratedNotification([FromQuery] bool useSms, [FromQuery] bool useSlack)
        {
            // Base Component
            INotifier notifier = new BasicEmailNotifier("admin@company.com");

            // Dynamically Wrap/Decorate
            if (useSms)
                notifier = new SmsDecorator(notifier, "555-0199");

            if (useSlack)
                notifier = new SlackDecorator(notifier, "devops-alerts");

            string result = notifier.Send("Deployment Completed.");

            return Ok(new
            {
                NotificationLog = result,
                Message = "Decorator successfully layered multiple behaviors dynamically without explosion of subclasses."
            });
        }

        // 10. Facade Example
        [HttpGet("facade")]
        public IActionResult PlaceOrder([FromQuery] string product)
        {
            var facade = new OrderFulfillmentFacade();
            var result = facade.PlaceOrder(product, 99.99m, "4111-1111-1111-1234", "123 Main St, NY");

            return Ok(new
            {
                result.Success,
                result.Message,
                Explanation = "Facade hid the complexity of Inventory, Payment, and Shipping behind a single PlaceOrder() method."
            });
        }

        // --- Behavioral Patterns --- //

        // 11. Observer Example
        [HttpGet("observer")]
        public IActionResult TriggerStockMarketTick([FromQuery] string symbol, [FromQuery] decimal newPrice)
        {
            var ticker = new StockTicker(symbol, newPrice - 5); // Base price before update
            
            // Subscribe distinct investors
            ticker.Attach(new RetailInvestor("Warren B."));
            ticker.Attach(new RetailInvestor("Charlie M."));
            
            // The magic happens here: When state changes, all dependencies are notified automatically
            var logs = ticker.UpdatePrice(newPrice);

            return Ok(new
            {
                TickerSymbol = symbol,
                NewPrice = newPrice,
                Notifications = logs,
                Message = "Observer seamlessly maintained consistency across multiple dependent subscriber objects!"
            });
        }

        // 12. Strategy Example
        [HttpGet("strategy")]
        public IActionResult ProcessCheckout([FromQuery] string paymentMethod, [FromQuery] decimal totalAmount)
        {
            var cart = new ShoppingCart();
            
            // Swap the concrete strategy based on user input
            if (paymentMethod.ToLower() == "paypal")
                cart.SetPaymentStrategy(new PayPalPayment("user@email.com"));
            else if (paymentMethod.ToLower() == "crypto")
                cart.SetPaymentStrategy(new CryptoPayment("0x123abc456def"));
            else 
                cart.SetPaymentStrategy(new CreditCardPayment("4111222233334444"));

            // Context executes identically regardless of strategy
            var result = cart.Checkout(totalAmount);

            return Ok(new
            {
                Result = result,
                Message = "Strategy dynamically swapped the encapsulated Payment algorithm completely independent from the ShoppingCart class!"
            });
        }

        // 13. State Example
        [HttpGet("state")]
        public IActionResult SimulateOrderLifecycle()
        {
            var order = new Order(); // Starts as Pending
            var logs = new System.Collections.Generic.List<string>();

            logs.Add($"[Initial State: {order.GetCurrentStateName()}]");
            
            // Pending -> Processing
            logs.Add(order.Process()); 
            logs.Add($"[New State: {order.GetCurrentStateName()}]");
            
            // Processing -> Shipped
            logs.Add(order.Ship());
            logs.Add($"[New State: {order.GetCurrentStateName()}]");

            // Attempt violation: Trying to cancel a shipped order
            logs.Add("-> ATTEMPTING TO CANCEL...");
            logs.Add(order.Cancel());
            logs.Add($"[Final State: {order.GetCurrentStateName()}]");

            return Ok(new
            {
                StateTransitions = logs,
                Message = "State altered the order object's internal behavior and enforcing transition rules without manual Switch/If checks!"
            });
        }

        // 14. Command Example
        [HttpGet("command")]
        public IActionResult ControlSmartHome([FromQuery] string action)
        {
            var light = new SmartLight();
            var remote = new SmartHomeRemote();
            var logs = new System.Collections.Generic.List<string>();

            ICommand cmd = action.ToLower() == "on" ? new TurnOnLightCommand(light) : new TurnOffLightCommand(light);
            
            logs.Add($"Executed: {remote.SubmitCommand(cmd)}");
            logs.Add($"Undo pushed: {remote.UndoLastCommand()}");

            return Ok(new
            {
                ActionLog = logs,
                Message = "Command objectified a method call (TurnOn/Off), allowing the Remote Invoker to queue and undo it universally!"
            });
        }

        // 15. Chain of Responsibility Example
        [HttpGet("chain")]
        public IActionResult ProcessSupportTicket([FromQuery] int severity, [FromQuery] string issue)
        {
            // Build the chain
            var l1 = new Level1Support();
            var l2 = new Level2Support();
            var l3 = new Level3Support();

            l1.SetNext(l2);
            l2.SetNext(l3);

            // Give the request to the first node in the chain
            var resolution = l1.HandleRequest(severity, issue);

            return Ok(new
            {
                TicketSeverity = severity,
                Issue = issue,
                Resolution = resolution,
                Message = "Chain of Responsibility passed the ticket through L1 -> L2 -> L3 until a compatible handler caught it."
            });
        }

        // 16. Iterator Example
        [HttpGet("iterator")]
        public IActionResult IteratePlaylist()
        {
            var playlist = new MusicPlaylist();
            playlist.AddSong(new Song { Title = "Bohemian Rhapsody", Artist = "Queen" });
            playlist.AddSong(new Song { Title = "Stairway to Heaven", Artist = "Led Zeppelin" });
            playlist.AddSong(new Song { Title = "Hotel California", Artist = "Eagles" });

            // Using the iterator
            var iterator = playlist.CreateIterator();
            var npList = new System.Collections.Generic.List<string>();

            while (iterator.HasNext())
            {
                var song = iterator.GetNext();
                npList.Add($"Playing: {song.Title} by {song.Artist}");
            }

            return Ok(new
            {
                PlaylistTraversal = npList,
                Message = "Iterator allowed traversal of custom MusicPlaylist data structures without exposing underlying Array/List indexes."
            });
        }

        // 17. Dependency Injection Example
        [HttpGet("dependency-injection")]
        public IActionResult DemonstrateDI()
        {
            // Constructor Injection (Already worked!)
            var constructorLog = _diLogger.Log("Request handled by Controller Constructor");

            // Property Injection (Manual Demonstration)
            var propDemo = new PropertyInjectionDemo();
            propDemo.Logger = _diLogger; // Assigning property
            var propLog = propDemo.ProcessData();

            // Method Injection (Passing dependency)
            var methodDemo = new MethodInjectionDemo();
            var methodLog = methodDemo.ProcessData(_diLogger);

            return Ok(new
            {
                Techniques = new[] {
                    new { Type = "Constructor", Output = constructorLog, Description = "Dependencies are injected via constructor. Best for required dependencies." },
                    new { Type = "Property", Output = propLog, Description = "Dependencies are assigned to public properties. Useful for optional dependencies." },
                    new { Type = "Method", Output = methodLog, Description = "Dependency is passed as an argument to the specific method that needs it." }
                },
                Lifetimes = new[] {
                    new { Name = "Transient", Id = _transient.Id.ToString(), Description = "Created every time it is requested. Useful for lightweight, stateless services." },
                    new { Name = "Scoped", Id = _scoped.Id.ToString(), Description = "Created once per request. Perfect for database contexts or user session data." },
                    new { Name = "Singleton", Id = _singleton.Id.ToString(), Description = "Created once and lives for the entire app lifetime. Used for caching or configuration." }
                },
                Message = "Dependency Injection (DI) manages object creation and lifetimes, drastically reducing coupling between components."
            });
        }
    }
}
