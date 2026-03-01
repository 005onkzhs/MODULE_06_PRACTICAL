using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0103
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var context = new TravelBookingContext();

            Console.WriteLine(" Система бронирования поездок");

            var myTrip = new TripDetails();

            try
            {
                Console.Write("Введите расстояние (км): ");
                myTrip.Distance = double.Parse(Console.ReadLine());

                Console.Write("Количество пассажиров: ");
                myTrip.PassengerCount = int.Parse(Console.ReadLine());

                Console.WriteLine("Выберите тип (0 - Взрослый, 1 - Ребенок, 2 - Пенсионер): ");
                myTrip.Type = (PassengerType)int.Parse(Console.ReadLine());

                Console.WriteLine("Выберите класс (0 - Эконом, 1 - Бизнес): ");
                myTrip.Class = (ServiceClass)int.Parse(Console.ReadLine());

                Console.Write("Наличие багажа? (y/n): ");
                myTrip.HasLuggage = Console.ReadLine().ToLower() == "y";

                Console.WriteLine("\nВыберите транспорт: 1-Самолет, 2-Поезд, 3-Автобус");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": context.SetStrategy(new FlightStrategy()); break;
                    case "2": context.SetStrategy(new TrainStrategy()); break;
                    case "3": context.SetStrategy(new BusStrategy()); break;
                    default: throw new Exception("Неверный выбор транспорта.");
                }

                decimal finalPrice = context.ExecuteCalculation(myTrip);

                Console.WriteLine($"ИТОГОВАЯ СТОИМОСТЬ: {finalPrice:F2} ТГ.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ОШИБКА: {ex.Message}");
            }


            Console.OutputEncoding = System.Text.Encoding.UTF8;
            StockExchange nyse = new StockExchange();

            StockExchange exchange = new StockExchange();

            // Создала наблюдателей
            var traderShon = new Trader("Барашек Шон");
            var traderAlena = new Trader("Алена Хэдвигус");
            var botBuyer = new TradingRobot("Hedwig-2.0", 100.0m, true); // Покупает если < 100
            var botSeller = new TradingRobot("Wisley_Twins_Sell", 500.0m, false); // Продает если > 500

            // Настройка подписок на лету
            exchange.Subscribe("BARSH", traderShon);
            exchange.Subscribe("BARSH", botBuyer);
            exchange.Subscribe("TAHW", traderAlena);
            exchange.Subscribe("TAHW", botSeller);
            exchange.Subscribe("WTS", traderShon);

            nyse.GenerateReport(); //Отчет

            // Имитация торгов (Just Imagination)
            nyse.UpdatePrice("BARSH", 105.0m);
            await Task.Delay(100); // Небольшая пауза для асинхронности

            nyse.UpdatePrice("BARSH", 98.5m); // Сработает botBuyer
            await Task.Delay(100);

            nyse.UpdatePrice("TAHW", 520.0m); // Сработает botSeller
            await Task.Delay(100);

            // Демонстрация удаления наблюдателя
            nyse.Unsubscribe("BARSH", traderShon);
            nyse.UpdatePrice("BARSH", 95.0m); 

            await Task.Delay(500);
            Console.WriteLine("\nТорги завершены.");

            Console.ReadKey();
        }
    }
}
