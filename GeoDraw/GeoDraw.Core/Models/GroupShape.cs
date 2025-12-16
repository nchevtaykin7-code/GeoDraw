using System.Collections.Generic;
using System.Linq;
using GeoDraw.Core.Services;  // <-- ЭТА СТРОКА РЕШАЕТ ПРОБЛЕМУ

namespace GeoDraw.Core.Models
{
    // ЭТАП 4+7: Паттерн Composite для группировки
    public class GroupShape : Shape
    {
        private List<Shape> children;

        public GroupShape()
        {
            children = new List<Shape>();
        }

        public void Add(Shape shape)
        {
            if (shape != null && !children.Contains(shape))
                children.Add(shape);
        }

        public void Remove(Shape shape)
        {
            children.Remove(shape);
        }

        public List<Shape> GetChildren()
        {
            return new List<Shape>(children);
        }

        public override double GetArea()
        {
            double total = 0;
            foreach (var child in children)
                total += child.GetArea();
            return total;
        }

        public override double GetPerimeter()
        {
            double total = 0;
            foreach (var child in children)
                total += child.GetPerimeter();
            return total;
        }

        public override bool Intersects(Shape other)
        {
            foreach (var child in children)
                if (child.Intersects(other))
                    return true;
            return false;
        }

        public override bool ContainsPoint(Point point)
        {
            foreach (var child in children)
                if (child.ContainsPoint(point))
                    return true;
            return false;
        }

        public override string GetShapeType() => "Group";

        public override object GetSerializableData()
        {
            var childrenData = new List<object>();
            foreach (var child in children)
            {
                childrenData.Add(new Dictionary<string, object>
                {
                    { "Type", child.GetShapeType() },
                    { "Data", child.GetSerializableData() }
                });
            }

            return new Dictionary<string, object>
            {
                { "Children", childrenData }
            };
        }

        public override void LoadFromData(object data)
        {
            var dict = data as Dictionary<string, object>;
            if (dict != null && dict.ContainsKey("Children"))
            {
                children.Clear();

                if (dict["Children"] is List<object> childrenList)
                {
                    foreach (var childObj in childrenList)
                    {
                        if (childObj is Dictionary<string, object> childDict)
                        {
                            string type = childDict["Type"]?.ToString() ?? "";
                            var childData = childDict["Data"];

                            Shape? child = ShapeFactory.CreateShape(type);
                            if (child != null)
                            {
                                child.LoadFromData(childData);
                                children.Add(child);
                            }
                        }
                    }
                }
            }
        }
    }
}