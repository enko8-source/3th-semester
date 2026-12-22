using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Level
    {
        public int Height;
        public int Width;
        public string Name;
        public string[,] Matrix;
        public Level(int h, int w, string name)
        {
            Height = h;
            Width = w;
            Name = name;

            Matrix = new string[Height, Width];

            for (int i = 0; i < Height; i++)
            {
                for (int j = 0; j < Width; j++)
                {
                    Matrix[i, j] = "0";
                }
            }
        }
        

        public void SaveToFile()
        {
            string[,] matrix = Matrix;
            string fileName = $@"C:\Users\Елизавета\Desktop\levels\{Name}.txt"; using (StreamWriter sw = new StreamWriter(fileName))
            {
                for (int i = 0;i < Height;i++)
                {
                    for (int j = 0; j < Width;j++)
                    {
                        sw.Write(matrix[i, j] + " ");
                    }
                    sw.WriteLine();
                }
            }
               
        }

        public static Level LoadFromFile(string fileName, string levelName)
        {
            string[] lines = File.ReadAllLines(fileName);

            int h = lines.Length; 
            int w = lines[0].Split(' ').Length; 

            Level level = new Level(h, w, levelName);


            for (int i = 0; i < h; i++)
            {
                string[] cells = lines[i].Split(' ');
                for (int j = 0; j < w; j++)
                {
                    level.Matrix[i, j] = cells[j];
                }
            }

            return level;
        }

        public void ChangeCell(int row, int col, string value)
        {
            Matrix[row, col] = value;
        }

    }
}
