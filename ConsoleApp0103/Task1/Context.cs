using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0103
{
    public class TravelBookingContext
    {
        private ICostCalculationStrategy _strategy;

        public void SetStrategy(ICostCalculationStrategy strategy)
        {
            _strategy = strategy;
        }

        public decimal ExecuteCalculation(TripDetails details)
        {
            // ВАЛИДАЦИЯ И ОБРАБОТКА ОШИБОК

            if (_strategy == null)
                throw new InvalidOperationException("Ошибка: Вы не выбрали тип транспорта!");

            if (details.Distance <= 0)
                throw new ArgumentException("Ошибка: Вы должны выбрать растоянгие больше 0! ");

            if (details.PassengerCount <= 0)
                throw new ArgumentException("Ошибка: Вы должны выбрать количество пассажиров хотя бы 1 или более!");

            try
            {
                return _strategy.Calculate(details);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: неправильный расчет счета! {ex.Message}");
                return 0;
            }
        }
    }
}
