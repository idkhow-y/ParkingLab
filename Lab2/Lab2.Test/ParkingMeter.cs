using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.Test
{
    internal class ParkingMeter
    {
        public int RemainingMinutes { get; private set; }
        public ParkingMeter()
        {
            RemainingMinutes = 0;
        }
    }
}
