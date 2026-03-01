using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0103
{
    public interface IObserver
    {
        string Name { get; }
        void Update(string stockSymbol, decimal price);
    }

    public interface ISubject
    {
        void Subscribe(string stockSymbol, IObserver observer);
        void Unsubscribe(string stockSymbol, IObserver observer);
        void Notify(string stockSymbol, decimal price);
    }
}

