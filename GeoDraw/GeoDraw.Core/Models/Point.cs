namespace GeoDraw.Core.Models
{
    // ЭТАП 2: Базовый класс Point
    // Точка в 2D пространстве с координатами X, Y
    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        // Формула расстояния между точками: √((x₂-x₁)² + (y₂-y₁)²)
        public double DistanceTo(Point other)
        {
            double dx = other.X - X;
            double dy = other.Y - Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}