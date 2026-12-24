using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _26ege
{
    public class TimeStamp
    {
        public int Hours;
        public int Minutes;
        public int Seconds;

        public TimeStamp(string stroka)
        {
            var line = stroka.Split(':');
            Hours = int.Parse(line[0]);
            Minutes = int.Parse(line[1]);
            Seconds = int.Parse(line[2]);
        }

        public bool IsBeforeDeadline()
        {
            if (Hours != 11) return Hours < 11;
            if (Minutes != 59) return Minutes < 59;
            return Seconds <= 59;
        }
    }
}
