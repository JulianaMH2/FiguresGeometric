using System;
using System.Collections.Generic;
using System.Text;

namespace FiguresGeometric.Backend
{
    public class Rhombus : Square
    {
        private double _d1;
        private double _d2;

        public double D1
        {
            get => _d1;
            set => _d1 = ValidateD1(value);
        }

        public double D2
        {
            get => _d2;
            set => _d2 = ValidateD2(value);
        }

        public Rhombus(string name, double a, double d1, double d2)
            : base(name, a)
        {
            D1 = d1;
            D2 = d2;
        }

        private double ValidateD1(double d)
        {
            if (d <= 0) throw new ArgumentException("D1 must be positive");
            return d;
        }

        private double ValidateD2(double d)
        {
            if (d <= 0) throw new ArgumentException("D2 must be positive");
            return d;
        }

        public override double GetArea() => (D1 * D2) / 2;
        public override double GetPerimeter() => 4 * A;
    }
}

