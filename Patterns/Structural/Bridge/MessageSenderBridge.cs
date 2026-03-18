namespace DesignPatternsAPI.Patterns.Structural.Bridge
{
    // <summary>
    // Bridge Pattern: Decouples an abstraction from its implementation so that the two can vary independently.
    // Use Case: A messaging system where the *type* of message (Alert, Promotional) and the *method* of sending (Email, SMS)
    // are independent dimensions. Without Bridge, you'd need AlertEmail, AlertSMS, PromoEmail, PromoSMS (M x N classes).
    // With Bridge, you need (M + N) classes.
    //
    // When to Use Bridge:
    // 1. Orthogonal Dimensions: When a class has two distinct axes of change (e.g., Shape/Color, Platform/Database, MessageType/Transport).
    // 2. Avoid Class Explosion: When you want to avoid creating a massive inheritance hierarchy combining every permutation.
    // </summary>

    // 1. Implementation (The "method" of doing things)
    public interface IMessageSender
    {
        string SendMessage(string title, string body);
    }

    // Concrete Implementation A
    public class EmailSender : IMessageSender
    {
        public string SendMessage(string title, string body)
        {
            return $"Sending EMAIL: Subject='{title}', Body='{body}'";
        }
    }

    // Concrete Implementation B
    public class SmsSender : IMessageSender
    {
        public string SendMessage(string title, string body)
        {
            return $"Sending SMS: Text='{title}: {body}'";
        }
    }

    // 2. Abstraction (The "what" is being done)
    public abstract class Message
    {
        // The Bridge: holds a reference to the implementation
        protected readonly IMessageSender _sender;

        protected Message(IMessageSender sender)
        {
            _sender = sender;
        }

        public abstract string Send();
    }

    // Refined Abstraction A
    public class AlertMessage : Message
    {
        private string _alertContent;

        public AlertMessage(IMessageSender sender, string alertContent) : base(sender)
        {
            _alertContent = alertContent;
        }

        public override string Send()
        {
            return _sender.SendMessage("URGENT ALERT", _alertContent);
        }
    }

    // Refined Abstraction B
    public class PromotionalMessage : Message
    {
        private string _promoOffer;

        public PromotionalMessage(IMessageSender sender, string promoOffer) : base(sender)
        {
            _promoOffer = promoOffer;
        }

        public override string Send()
        {
            return _sender.SendMessage("Special Offer", _promoOffer);
        }
    }
}
