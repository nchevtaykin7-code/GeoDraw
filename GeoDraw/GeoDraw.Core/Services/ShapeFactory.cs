using GeoDraw.Core.Models;

namespace GeoDraw.Core.Services
{
    // ЭТАП 4: Паттерн Factory - создание фигур по типу
    public static class ShapeFactory
    {
        public static Shape? CreateShape(string type, params object[] parameters)
        {
            switch (type.ToLower())
            {
                case "line":
                    if (parameters.Length >= 4)
                    {
                        var start = new Point((double)parameters[0], (double)parameters[1]);
                        var end = new Point((double)parameters[2], (double)parameters[3]);
                        return new LineShape(start, end);
                    }
                    return new LineShape();

                case "rectangle":
                    if (parameters.Length >= 4)
                    {
                        var topLeft = new Point((double)parameters[0], (double)parameters[1]);
                        double width = (double)parameters[2];
                        double height = (double)parameters[3];
                        return new RectangleShape(topLeft, width, height);
                    }
                    return new RectangleShape();

                case "circle":
                    if (parameters.Length >= 3)
                    {
                        var center = new Point((double)parameters[0], (double)parameters[1]);
                        double radius = (double)parameters[2];
                        return new CircleShape(center, radius);
                    }
                    return new CircleShape();

                case "group":
                    return new GroupShape();

                default:
                    return null;
            }
        }
    }
}