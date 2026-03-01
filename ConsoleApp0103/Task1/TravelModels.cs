using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp0103
{
    public enum ServiceClass { Economy, Business }
    public enum PassengerType { Adult, Child, Senior }

    public class TripDetails
    {
        public double Distance { get; set; }
        public int PassengerCount { get; set; }
        public PassengerType Type { get; set; }
        public ServiceClass Class { get; set; }
        public bool HasLuggage { get; set; }
        public int ConnectionCount { get; set; } 
    }
}
