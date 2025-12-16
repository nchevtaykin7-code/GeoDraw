namespace GeoDraw.Core.Models
{
    // ЭТАП 2: Линия между двумя точками
    public class Line
    {
        public Point Start { get; set; }
        public Point End { get; set; }

        public Line(Point start, Point end)
        {
            Start = start;
            End = end;
        }

        public double Length()
        {
            return Start.DistanceTo(End);
        }

        // ЭТАП 1: Пересечение линий (алгоритм параметрических уравнений)
        public bool IntersectsWith(Line other)
        {
            double x1 = Start.X, y1 = Start.Y;
            double x2 = End.X, y2 = End.Y;
            double x3 = other.Start.X, y3 = other.Start.Y;
            double x4 = other.End.X, y4 = other.End.Y;

            double denom = (x1 - x2) * (y3 - y4) - (y1 - y2) * (x3 - x4);

            if (Math.Abs(denom) < 1e-10)
                return false;

            double t = ((x1 - x3) * (y3 - y4) - (y1 - y3) * (x3 - x4)) / denom;
            double s = -((x1 - x2) * (y1 - y3) - (y1 - y2) * (x1 - x3)) / denom;

            return t >= 0 && t <= 1 && s >= 0 && s <= 1;
        }
    }
}