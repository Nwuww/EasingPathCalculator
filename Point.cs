using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasingPathPositionCalculator
{
    public class Point(double x, int beat, (int, int) pos)
    {
        public double X { get; set; } = x;
        public int Beat { get; set; } = beat;
        public (int, int) Pos { get; set; } = pos;

        public override string ToString()
        => $"{Beat}:{Pos.Item1}/{Pos.Item2} ==> {X:F3}";
    }
}
