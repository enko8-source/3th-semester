using System;
using System.Collections.Generic;
using System.IO;

namespace _26ege
{
    class Program
    {
        static void Main()
        {
            var lines = File.ReadAllLines("C:\\Users\\Елизавета\\Desktop\\demo_26.txt");
            var header = lines[0].Split(' ');
            int n = int.Parse(header[0]);
            int k = int.Parse(header[1]);

            var entries = new List<FullLine>();
            for (int i = 1; i <= n; i++)
                entries.Add(new FullLine(lines[i]));

            var clientSum = new Dictionary<int, int>();
            var backups = new List<int>();
            int buffer = 0;

            foreach (var e in entries)
            {
                int id = e.Client.ID;

                if (!clientSum.ContainsKey(id))
                    clientSum[id] = 0;
                clientSum[id] += e.Volume.Kb;

                buffer += e.Volume.Kb;
                if (buffer > k)
                {
                    if (e.Time.IsBeforeDeadline())
                        backups.Add(buffer);
                    buffer = 0;
                }
            }

            int topClient = -1;
            int topSum = -1;

            foreach (var pair in clientSum)
            {
                if (pair.Value > topSum || (pair.Value == topSum && pair.Key < topClient))
                {
                    topSum = pair.Value;
                    topClient = pair.Key;
                }
            }

            int max1 = -1, max2 = -1;

            foreach (int b in backups)
            {
                if (b > max1)
                {
                    max2 = max1;
                    max1 = b;
                }
                else if (b > max2)
                {
                    max2 = b;
                }
            }

            int backupSum = 0;
            if (max1 > 0) backupSum += max1;
            if (max2 > 0) backupSum += max2;

            Console.WriteLine($"{topClient} {backupSum}");
        }
    }
}