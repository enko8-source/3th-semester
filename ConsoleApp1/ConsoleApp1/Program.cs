using System;
using System.Text;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Меню:");
                Console.WriteLine("1) создать уровень");
                Console.WriteLine("2) изменить уровень");
                Console.WriteLine("3) выход");
                string result = Console.ReadLine();
                string name = "";
                switch (result)
                {
                    case "1":
                        {
                            Console.WriteLine("Введите высоту уровня");
                            int height = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("введите ширину уровня");
                            int weight = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Введите имя уровня");
                            name = Console.ReadLine();
                            Level level = new Level(height, weight, name);
                            level.SaveToFile();
                            break;
                        }
                    case "2":
                        {
                            Console.WriteLine("Введите имя файла (без .txt)");
                            name = Console.ReadLine();

                            string fileName = @"C:\Users\Елизавета\Desktop\levels\" + name + ".txt";
                            Level level = Level.LoadFromFile(fileName, name);
                            Console.WriteLine("Уровень:");
                            for (int i = 0; i < level.Height; i++)
                            {
                                for (int j = 0; j < level.Width; j++)
                                {
                                    Console.Write(level.Matrix[i, j] + " ");
                                }
                                Console.WriteLine();
                            }
                            Console.WriteLine("Введите строку (от 0 до " + (level.Height - 1) + ")");
                            int row = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Введите столбец (от 0 до " + (level.Width - 1) + ")");
                            int col = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Введите новое значение");
                            string val = Console.ReadLine();
                            level.ChangeCell(row, col, val);

                            level.SaveToFile();
                            break;
                        }
                    case "3":
                        {
                            break;
                        }
                }
            }
        }
    }
}
