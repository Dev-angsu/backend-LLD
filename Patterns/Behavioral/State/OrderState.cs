namespace DesignPatternsAPI.Patterns.Behavioral.State
{
    // <summary>
    // State Pattern: Allows an object to alter its behavior when its internal state changes.
    // The object will appear to change its class.
    // 
    // Use Case: An E-Commerce Order that goes through states: Pending -> Shipped -> Delivered.
    // You cannot "Cancel" an order if it's already "Shipped". The State Pattern encodes these rules into classes rather than massive switch statements.
    //
    // When to Use:
    // 1. Complex State Machines: When an object's behavior depends on its state, and it must change its behavior at runtime.
    // 2. Replacing Conditionals: When you have operations containing large, multipart conditional statements that depend on the object's state.
    // </summary>

    // 1. Context (The object whose state changes)
    public class Order
    {
        // Maintains a reference to the current state
        private IOrderState _state = null!;

        public Order()
        {
            // Initial State
            TransitionTo(new PendingState());
        }

        public void TransitionTo(IOrderState state)
        {
            _state = state;
            _state.SetContext(this);
        }

        // The Context delegates the requests to the current state object.
        public string Process() => _state.ProcessOrder();
        public string Cancel() => _state.CancelOrder();
        public string Ship() => _state.ShipOrder();
        public string GetCurrentStateName() => _state.GetType().Name.Replace("State", "");
    }

    // 2. State Interface
    public interface IOrderState
    {
        void SetContext(Order context);
        string ProcessOrder();
        string CancelOrder();
        string ShipOrder();
    }

    // 3. Concrete States
    public abstract class BaseState : IOrderState
    {
        protected Order _context = null!;
        public void SetContext(Order context) => _context = context;

        // Default behavior (can be overridden)
        public virtual string ProcessOrder() => "Action not allowed in current state.";
        public virtual string CancelOrder() => "Action not allowed in current state.";
        public virtual string ShipOrder() => "Action not allowed in current state.";
    }

    public class PendingState : BaseState
    {
        public override string ProcessOrder()
        {
            _context.TransitionTo(new ProcessingState());
            return "Order moved from Pending to Processing.";
        }

        public override string CancelOrder()
        {
            _context.TransitionTo(new CancelledState());
            return "Order successfully Cancelled.";
        }
    }

    public class ProcessingState : BaseState
    {
        public override string ShipOrder()
        {
            _context.TransitionTo(new ShippedState());
            return "Order processed and now Shipped!";
        }

        public override string CancelOrder()
        {
            _context.TransitionTo(new CancelledState());
            return "Processing stopped. Order successfully Cancelled.";
        }
    }

    public class ShippedState : BaseState
    {
        public override string CancelOrder()
        {
            return "FAILED: Cannot cancel an order that is already shipped!";
        }
    }

    public class CancelledState : BaseState
    {
        // No transitions out of Cancelled State are allowed
    }
}
