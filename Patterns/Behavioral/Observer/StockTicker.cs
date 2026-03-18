using System;
using System.Collections.Generic;

namespace DesignPatternsAPI.Patterns.Behavioral.Observer
{
    // <summary>
    // Observer Pattern: Defines a one-to-many dependency so that when one object changes state,
    // all its dependents are notified and updated automatically.
    // 
    // Use Case: A Stock Market Ticker where multiple investors (subscribers) are automatically
    // notified when the price of a specific stock changes.
    //
    // When to Use:
    // 1. Event Handling: When changes to one object require changing others, and you don't know how many objects need to be changed in advance.
    // 2. Publish-Subscribe: When you want to decouple the publisher of an event from its consumers.
    // </summary>

    // 1. Observer Interface (The Subscribers)
    public interface IInvestor
    {
        string Update(string stockSymbol, decimal price);
    }

    // 2. Concrete Observer
    public class RetailInvestor : IInvestor
    {
        private readonly string _name;

        public RetailInvestor(string name)
        {
            _name = name;
        }

        public string Update(string stockSymbol, decimal price)
        {
            return $"[{_name}] Notified: {stockSymbol} is now at ${price}";
        }
    }

    // 3. Subject Interface (The Publisher)
    public interface IStockTicker
    {
        void Attach(IInvestor investor);
        void Detach(IInvestor investor);
        List<string> Notify();
    }

    // 4. Concrete Subject
    public class StockTicker : IStockTicker
    {
        private readonly string _symbol;
        private decimal _price;
        private readonly List<IInvestor> _investors = new List<IInvestor>();

        public StockTicker(string symbol, decimal initialPrice)
        {
            _symbol = symbol;
            _price = initialPrice;
        }

        public void Attach(IInvestor investor)
        {
            _investors.Add(investor);
        }

        public void Detach(IInvestor investor)
        {
            _investors.Remove(investor);
        }

        public List<string> UpdatePrice(decimal newPrice)
        {
            _price = newPrice;
            // The magic of Observer: Internal state change triggers an automatic broadcast
            return Notify(); 
        }

        public List<string> Notify()
        {
            var notifications = new List<string>();
            foreach (var investor in _investors)
            {
                notifications.Add(investor.Update(_symbol, _price));
            }
            return notifications;
        }
    }
}
