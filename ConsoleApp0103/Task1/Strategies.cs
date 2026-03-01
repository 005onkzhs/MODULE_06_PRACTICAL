using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0103
{
    // 1. СТРАТЕГИЯ: САМОЛЕТ
    public class FlightStrategy : ICostCalculationStrategy
    {
        public decimal Calculate(TripDetails details)
        {
            decimal basePrice = (decimal)details.Distance * 0.75m;

            if (details.Class == ServiceClass.Business) basePrice *= 2.8m;

            if (details.HasLuggage) basePrice += 50m * details.PassengerCount;

            basePrice += 30m;

            return ApplyCommonDiscounts(basePrice, details);
        }

        private decimal ApplyCommonDiscounts(decimal price, TripDetails details)
        {
            if (details.Type == PassengerType.Child) return price * 0.5m;
            if (details.Type == PassengerType.Senior) return price * 0.7m;
            return price * details.PassengerCount;
        }
    }

    // 2. СТРАТЕГИЯ: ПОЕЗД
    public class TrainStrategy : ICostCalculationStrategy
    {
        public decimal Calculate(TripDetails details)
        {
            decimal basePrice = (decimal)details.Distance * 0.25m;

            if (details.Class == ServiceClass.Business) basePrice *= 1.8m;

            if (details.ConnectionCount > 0) basePrice *= 0.85m;

            decimal total = basePrice * details.PassengerCount;
            if (details.Type == PassengerType.Child) total *= 0.6m;

            return total;
        }
    }

    // 3. СТРАТЕГИЯ: АВТОБУС
    public class BusStrategy : ICostCalculationStrategy
    {
        public decimal Calculate(TripDetails details)
        {
            decimal regionalRate = 1.1m;
            decimal basePrice = (decimal)details.Distance * 0.12m * regionalRate;

            if (details.PassengerCount >= 5) basePrice *= 0.9m;

            return basePrice * details.PassengerCount;
        }
    }
}
