using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0103
{
    public class Trader : IObserver
    {
        public string Name { get; }
        public Trader(string name) => Name = name;

        public void Update(string stockSymbol, decimal price)
        {
            Console.WriteLine($"[Уведомление Трейдеру {Name}]: {stockSymbol} сейчас стоит {price:F2}");
        }
    }

    public class TradingRobot : IObserver
    {
        public string Name { get; }
        private decimal _limitPrice;
        private bool _isBuyRobot;

        public TradingRobot(string name, decimal limitPrice, bool isBuyRobot)
        {
            Name = name;
            _limitPrice = limitPrice;
            _isBuyRobot = isBuyRobot;
        }

        public void Update(string stockSymbol, decimal price)
        {
            if (_isBuyRobot && price <= _limitPrice)
            {
                Console.WriteLine($"[РОБОТ {Name}]: !!! ПОКУПКА {stockSymbol} по цене {price:F2} (Лимит: {_limitPrice}) !!!");
            }
            else if (!_isBuyRobot && price >= _limitPrice)
            {
                Console.WriteLine($"[РОБОТ {Name}]: !!! ПРОДАЖА {stockSymbol} по цене {price:F2} (Лимит: {_limitPrice}) !!!");
            }
        }
    }
}
