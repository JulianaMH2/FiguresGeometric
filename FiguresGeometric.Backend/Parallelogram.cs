using System;
using System.Collections.Generic;
using System.Text;

namespace FiguresGeometric.Backend
{
    public class Parallelogram : Rectangle
    {
        private double _h;

        public double H
        {
            get => _h;
            set => _h = ValidateH(value);
        }

        public Parallelogram(string name, double a, double b, double h)
            : base(name, a, b)
        {
            H = h;
        }

        private double ValidateH(double h)
        {
            if (h <= 0) throw new ArgumentException("H must be positive");
            return h;
        }

        public override double GetArea() => B * H;
        public override double GetPerimeter() => 2 * (A + B);
    }
}
