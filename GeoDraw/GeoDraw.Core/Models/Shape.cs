namespace GeoDraw.Core.Models
{
    // ЭТАП 2: Абстрактный класс - шаблон для всех фигур
    public abstract class Shape
    {
        public string Id { get; set; }
        public bool IsSelected { get; set; }

        protected Shape()
        {
            Id = Guid.NewGuid().ToString();
            IsSelected = false;
        }

        // ЭТАП 3: Обязательные методы для всех фигур
        public abstract double GetArea();
        public abstract double GetPerimeter();
        public abstract bool Intersects(Shape other);
        public abstract bool ContainsPoint(Point point);

        // ЭТАП 6: Сериализация для сохранения в файл
        public abstract string GetShapeType();
        public abstract object GetSerializableData();
        public abstract void LoadFromData(object data);
    }
}