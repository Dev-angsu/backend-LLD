namespace DesignPatternsAPI.Patterns.Structural.Decorator
{
    // <summary>
    // Decorator Pattern: Attach additional responsibilities to an object dynamically.
    // Provide a flexible alternative to subclassing for extending functionality.
    // 
    // Use Case: A base Email Notifier that can be dynamically "decorated" with SMS and Slack integrations
    // based on user preferences.
    //
    // When to Use Decorator:
    // 1. On-the-fly behavior: When you need to add behaviors to individual objects at runtime without affecting other objects.
    // 2. Exploding Subclasses: Instead of Notifier, NotifierWithSMS, NotifierWithSlack, NotifierWithSMSAndSlack... you just wrap them.
    // </summary>

    // 1. Component Interface
    public interface INotifier
    {
        string Send(string message);
    }

    // 2. Concrete Component (The core behavior)
    public class BasicEmailNotifier : INotifier
    {
        private readonly string _emailAddress;

        public BasicEmailNotifier(string emailAddress)
        {
            _emailAddress = emailAddress;
        }

        public string Send(string message)
        {
            return $"EMAIL sent to {_emailAddress}: '{message}'";
        }
    }

    // 3. Base Decorator
    public abstract class NotifierDecorator : INotifier
    {
        // Reference to the wrapped component
        protected readonly INotifier _wrappedNotifier;

        public NotifierDecorator(INotifier wrappedNotifier)
        {
            _wrappedNotifier = wrappedNotifier;
        }

        public virtual string Send(string message)
        {
            // Delegate default behavior
            return _wrappedNotifier.Send(message);
        }
    }

    // 4. Concrete Decorators Add Behavior
    public class SmsDecorator : NotifierDecorator
    {
        private readonly string _phoneNumber;

        public SmsDecorator(INotifier wrappedNotifier, string phoneNumber) : base(wrappedNotifier)
        {
            _phoneNumber = phoneNumber;
        }

        public override string Send(string message)
        {
            // First run the wrapped behavior
            string baseResult = base.Send(message);
            // Then add the new behavior
            string newResult = $"SMS sent to {_phoneNumber}: '{message}'";

            return $"{baseResult}  |  {newResult}";
        }
    }

    public class SlackDecorator : NotifierDecorator
    {
        private readonly string _channel;

        public SlackDecorator(INotifier wrappedNotifier, string channel) : base(wrappedNotifier)
        {
            _channel = channel;
        }

        public override string Send(string message)
        {
            string baseResult = base.Send(message);
            string newResult = $"SLACK message sent to #{_channel}: '{message}'";

            return $"{baseResult}  |  {newResult}";
        }
    }
}
