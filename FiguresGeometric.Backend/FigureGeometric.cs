namespace FiguresGeometric.Backend
{
    public abstract class GeometricFigure
    {
        public string Name { get; set; }

        public abstract double GetArea();
        public abstract double GetPerimeter();

        public override string ToString()
        {
            return $"{Name,-15} => Area.....: {GetArea(),15:N5}     Perimiter: {GetPerimeter(),15:N5}";
        }
    }
}