using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class LevelEditor
    {
        Level Level;

        public LevelEditor(Level level)
        {
            Level = level;
        }

        public void ChangeCell(int row, int col, string value)
        {
            Level.Matrix[row, col] = value;
        }

        public void CellClean(int row, int col)
        {
            Level.Matrix[row, col] = "0";
        }
    }
}
