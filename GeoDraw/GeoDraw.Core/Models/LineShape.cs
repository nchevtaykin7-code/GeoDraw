using System.Collections.Generic;

namespace GeoDraw.Core.Models
{
    public class LineShape : Shape
    {
        public Point Start { get; set; }
        public Point End { get; set; }

        public LineShape(Point start, Point end)
        {
            Start = start;
            End = end;
        }

        public LineShape()
        {
            Start = new Point(0, 0);
            End = new Point(0, 0);
        }

        public override double GetArea() => 0;

        public override double GetPerimeter() => Start.DistanceTo(End);

        public override bool Intersects(Shape other)
        {
            if (other is LineShape otherLine)
            {
                Line l1 = new Line(Start, End);
                Line l2 = new Line(otherLine.Start, otherLine.End);
                return l1.IntersectsWith(l2);
            }
            else if (other is RectangleShape rect)
                return rect.Intersects(this);
            else if (other is CircleShape circle)
                return circle.Intersects(this);
            return false;
        }

        public override bool ContainsPoint(Point point)
        {
            double threshold = 5.0;
            double dist = DistanceToSegment(point);
            return dist < threshold;
        }

        private double DistanceToSegment(Point p)
        {
            double dx = End.X - Start.X;
            double dy = End.Y - Start.Y;
            double lengthSquared = dx * dx + dy * dy;

            if (lengthSquared == 0)
                return p.DistanceTo(Start);

            double t = Math.Max(0, Math.Min(1,
                ((p.X - Start.X) * dx + (p.Y - Start.Y) * dy) / lengthSquared));

            Point projection = new Point(Start.X + t * dx, Start.Y + t * dy);
            return p.DistanceTo(projection);
        }

        public override string GetShapeType() => "Line";

        public override object GetSerializableData()
        {
            return new Dictionary<string, object>
            {
                { "StartX", Start.X },
                { "StartY", Start.Y },
                { "EndX", End.X },
                { "EndY", End.Y }
            };
        }

        public override void LoadFromData(object data)
        {
            var dict = data as Dictionary<string, object>;
            if (dict != null)
            {
                Start = new Point(
                    Convert.ToDouble(dict["StartX"]),
                    Convert.ToDouble(dict["StartY"])
                );
                End = new Point(
                    Convert.ToDouble(dict["EndX"]),
                    Convert.ToDouble(dict["EndY"])
                );
            }
        }
    }
}