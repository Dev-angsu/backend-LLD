namespace DesignPatternsAPI.Patterns.Behavioral.ChainOfResponsibility
{
    // <summary>
    // Chain of Responsibility Pattern: Passes requests along a chain of handlers.
    // Upon receiving a request, each handler decides either to process it or to pass it to the next handler.
    // 
    // Use Case: A Customer Support Ticketing System. A ticket comes in with a certain severity severity level.
    // Level 1 Support tries to handle it. If it's too complex, it passes to Level 2. If L2 can't, it goes to L3.
    //
    // When to Use:
    // 1. Multiple Handlers: When more than one object may handle a request, and the handler isn't known a priori.
    // 2. Dynamic Chains: When you want to issue a request to one of several objects without explicitly specifying the receiver.
    // </summary>

    // 1. Handler Interface
    public interface ISupportHandler
    {
        void SetNext(ISupportHandler handler);
        string HandleRequest(int severityLevel, string issue);
    }

    // 2. Base Handler (Boilerplate logic for passing to next in chain)
    public abstract class BaseSupportHandler : ISupportHandler
    {
        private ISupportHandler _nextHandler;

        public void SetNext(ISupportHandler handler)
        {
            _nextHandler = handler;
        }

        public virtual string HandleRequest(int severityLevel, string issue)
        {
            if (_nextHandler != null)
            {
                return _nextHandler.HandleRequest(severityLevel, issue);
            }
            return $"[UNHANDLED] No one could resolve issue: {issue}";
        }
    }

    // 3. Concrete Handlers
    public class Level1Support : BaseSupportHandler
    {
        public override string HandleRequest(int severityLevel, string issue)
        {
            if (severityLevel <= 1)
            {
                return $"[L1 Support] Handled simple issue: '{issue}'. Have you tried turning it off and on?";
            }
            else
            {
                return base.HandleRequest(severityLevel, issue); // Pass to next
            }
        }
    }

    public class Level2Support : BaseSupportHandler
    {
        public override string HandleRequest(int severityLevel, string issue)
        {
            if (severityLevel == 2)
            {
                return $"[L2 Support] Handled moderate issue: '{issue}'. Running advanced diagnostics.";
            }
            else
            {
                return base.HandleRequest(severityLevel, issue); // Pass to next
            }
        }
    }

    public class Level3Support : BaseSupportHandler
    {
        public override string HandleRequest(int severityLevel, string issue)
        {
            if (severityLevel >= 3)
            {
                return $"[L3 Engineering] Escalated and handled critical issue: '{issue}'. Patching production DB.";
            }
            else
            {
                return base.HandleRequest(severityLevel, issue);
            }
        }
    }
}
