using System.Collections.Generic;

namespace GeoDraw.Core.Models
{
    public class CircleShape : Shape
    {
        public Point Center { get; set; }
        public double Radius { get; set; }

        public CircleShape(Point center, double radius)
        {
            Center = center;
            Radius = radius;
        }

        public CircleShape()
        {
            Center = new Point(0, 0);
            Radius = 0;
        }

        // ЭТАП 3: Площадь = π × r²
        public override double GetArea() => Math.PI * Radius * Radius;

        // ЭТАП 3: Периметр = 2π × r
        public override double GetPerimeter() => 2 * Math.PI * Radius;

        public override bool Intersects(Shape other)
        {
            if (other is CircleShape circle)
            {
                double distance = Center.DistanceTo(circle.Center);
                return distance < (Radius + circle.Radius);
            }
            else if (other is RectangleShape rect)
            {
                // ЭТАП 1: Круг-квадрат пересечение
                double closestX = Math.Clamp(Center.X, rect.TopLeft.X, rect.TopLeft.X + rect.Width);
                double closestY = Math.Clamp(Center.Y, rect.TopLeft.Y, rect.TopLeft.Y + rect.Height);
                Point closestPoint = new Point(closestX, closestY);

                return Center.DistanceTo(closestPoint) <= Radius;
            }
            else if (other is LineShape line)
            {
                double dist = DistanceToSegment(line.Start, line.End);
                return dist <= Radius;
            }
            return false;
        }

        private double DistanceToSegment(Point lineStart, Point lineEnd)
        {
            double dx = lineEnd.X - lineStart.X;
            double dy = lineEnd.Y - lineStart.Y;
            double lengthSquared = dx * dx + dy * dy;

            if (lengthSquared == 0)
                return Center.DistanceTo(lineStart);

            double t = Math.Max(0, Math.Min(1,
                ((Center.X - lineStart.X) * dx + (Center.Y - lineStart.Y) * dy) / lengthSquared));

            Point projection = new Point(lineStart.X + t * dx, lineStart.Y + t * dy);
            return Center.DistanceTo(projection);
        }

        public override bool ContainsPoint(Point point)
        {
            return Center.DistanceTo(point) <= Radius;
        }

        public override string GetShapeType() => "Circle";

        public override object GetSerializableData()
        {
            return new Dictionary<string, object>
            {
                { "CenterX", Center.X },
                { "CenterY", Center.Y },
                { "Radius", Radius }
            };
        }

        public override void LoadFromData(object data)
        {
            var dict = data as Dictionary<string, object>;
            if (dict != null)
            {
                Center = new Point(
                    Convert.ToDouble(dict["CenterX"]),
                    Convert.ToDouble(dict["CenterY"])
                );
                Radius = Convert.ToDouble(dict["Radius"]);
            }
        }
    }
}