using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _26ege
{
    public class FullLine
    {
        public TimeStamp Time;
        public Identifier Client;
        public DataVolume Volume;

        public FullLine(string line)
        {
            var p = line.Split(' ');
            Time = new TimeStamp(p[0]);
            Client = new Identifier(int.Parse(p[1]));
            Volume = new DataVolume(int.Parse(p[2]));
        }
    }
}
