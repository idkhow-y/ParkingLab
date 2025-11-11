using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2.Test
{
    public class ParkingMeter
    {
        public int RemainingMinutes { get; private set; }
        public ParkingMeter()
        {
            RemainingMinutes = 0;
        }
        public void AddTime(int minutes)
        {
            if (minutes <= 0)
                throw new ArgumentException("Кількість хвилин повинна бути додатною!");
            RemainingMinutes += minutes;
        }

        public void Tick(int minutesPassed)
        {
            if (minutesPassed < 0)
                throw new ArgumentException("Кількість хвилин, що минула, не може бути від’ємною!");

            RemainingMinutes -= minutesPassed;
            if (RemainingMinutes < 0)
                RemainingMinutes = 0;
        }
        public bool IsExpired => RemainingMinutes <= 0;
    }
}