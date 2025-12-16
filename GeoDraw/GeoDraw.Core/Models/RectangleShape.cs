using System.Collections.Generic;

namespace GeoDraw.Core.Models
{
    public class RectangleShape : Shape
    {
        public Point TopLeft { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }

        public RectangleShape(Point topLeft, double width, double height)
        {
            TopLeft = topLeft;
            Width = width;
            Height = height;
        }

        public RectangleShape()
        {
            TopLeft = new Point(0, 0);
            Width = 0;
            Height = 0;
        }

        // ЭТАП 3: Площадь = ширина × высота
        public override double GetArea() => Math.Abs(Width * Height);

        // ЭТАП 3: Периметр = 2(ширина + высота)
        public override double GetPerimeter() => 2 * (Math.Abs(Width) + Math.Abs(Height));

        public override bool Intersects(Shape other)
        {
            if (other is RectangleShape rect)
            {
                return !(TopLeft.X + Width < rect.TopLeft.X ||
                         rect.TopLeft.X + rect.Width < TopLeft.X ||
                         TopLeft.Y + Height < rect.TopLeft.Y ||
                         rect.TopLeft.Y + rect.Height < TopLeft.Y);
            }
            else if (other is CircleShape circle)
                return circle.Intersects(this);
            else if (other is LineShape line)
            {
                Line[] edges = GetEdges();
                Line l = new Line(line.Start, line.End);

                foreach (var edge in edges)
                    if (l.IntersectsWith(edge))
                        return true;

                return ContainsPoint(line.Start) || ContainsPoint(line.End);
            }
            return false;
        }

        private Line[] GetEdges()
        {
            Point tl = TopLeft;
            Point tr = new Point(TopLeft.X + Width, TopLeft.Y);
            Point bl = new Point(TopLeft.X, TopLeft.Y + Height);
            Point br = new Point(TopLeft.X + Width, TopLeft.Y + Height);

            return new Line[]
            {
                new Line(tl, tr),
                new Line(tr, br),
                new Line(br, bl),
                new Line(bl, tl)
            };
        }

        public override bool ContainsPoint(Point point)
        {
            return point.X >= TopLeft.X && point.X <= TopLeft.X + Width &&
                   point.Y >= TopLeft.Y && point.Y <= TopLeft.Y + Height;
        }

        public override string GetShapeType() => "Rectangle";

        public override object GetSerializableData()
        {
            return new Dictionary<string, object>
            {
                { "TopLeftX", TopLeft.X },
                { "TopLeftY", TopLeft.Y },
                { "Width", Width },
                { "Height", Height }
            };
        }

        public override void LoadFromData(object data)
        {
            var dict = data as Dictionary<string, object>;
            if (dict != null)
            {
                TopLeft = new Point(
                    Convert.ToDouble(dict["TopLeftX"]),
                    Convert.ToDouble(dict["TopLeftY"])
                );
                Width = Convert.ToDouble(dict["Width"]);
                Height = Convert.ToDouble(dict["Height"]);
            }
        }
    }
}