namespace FiguresGeometric.Backend
{
    public class Square : GeometricFigure
    {
        private double _a;

        public double A
        {
            get => _a;
            set => _a = ValidateA(value);
        }

        public Square(string name, double a)
        {
            Name = name;
            A = a;
        }

        private double ValidateA(double a)
        {
            if (a <= 0) throw new ArgumentException("A must be positive");
            return a;
        }

        public override double GetArea() => A * A;
        public override double GetPerimeter() => 4 * A;
    }
}