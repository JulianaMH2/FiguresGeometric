namespace FiguresGeometric.Backend
{
    public class Circle : GeometricFigure
    {
        private double _r;

        public double R
        {
            get => _r;
            set => _r = ValidateR(value);
        }

        public Circle(string name, double r)
        {
            Name = name;
            R = r;
        }

        private double ValidateR(double r)
        {
            if (r <= 0) throw new ArgumentException("R must be positive");
            return r;
        }

        public override double GetArea() => Math.PI * R * R;
        public override double GetPerimeter() => 2 * Math.PI * R;
    }
}