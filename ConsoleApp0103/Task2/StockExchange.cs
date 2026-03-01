using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0103
{
     public class StockExchange : ISubject
    {
        private readonly Dictionary<string, List<IObserver>> _observers = new Dictionary<string, List<IObserver>>();

        public void Subscribe(string stockSymbol, IObserver observer)
        {
            if (!_observers.ContainsKey(stockSymbol))
                _observers[stockSymbol] = new List<IObserver>();

            _observers[stockSymbol].Add(observer);
            Console.WriteLine("[LOG]: " + observer.Name + " подписался на " + stockSymbol);
        }

        public void Unsubscribe(string stockSymbol, IObserver observer)
        {
            if (_observers.ContainsKey(stockSymbol))
            {
                _observers[stockSymbol].Remove(observer);
                Console.WriteLine("[LOG]: " + observer.Name + " отписался от " + stockSymbol);
            }
        }

        public void UpdatePrice(string stockSymbol, decimal newPrice)
        {
            Console.WriteLine("\n[БИРЖА]: Новая цена " + stockSymbol + " = " + newPrice.ToString("C"));
            Notify(stockSymbol, newPrice);
        }

        public void Notify(string stockSymbol, decimal price)
        {
            if (_observers.ContainsKey(stockSymbol))
            {
                foreach (var observer in _observers[stockSymbol].ToList())
                {
                    Task.Run(() => observer.Update(stockSymbol, price));
                }
            }
        }

        public void GenerateReport()
        {
            Console.WriteLine("\n ОТЧЕТ ПО ПОДПИСЧИКАМ");
            foreach (var stock in _observers)
            {
                string names = string.Join(", ", stock.Value.Select(o => o.Name));
                Console.WriteLine("Акция " + stock.Key + ": [" + names + "]");
            }
        }

    }
}
