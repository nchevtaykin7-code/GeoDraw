using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using GeoDraw.Core.Models;

namespace GeoDraw.Core.Services
{
    // ЭТАП 6+9: Сохранение/загрузка сцены в .geo файл (JSON)
    public static class SceneSerializer
    {
        public static void SaveScene(List<Shape> shapes, string filePath)
        {
            var sceneData = new List<Dictionary<string, object>>();

            foreach (var shape in shapes)
            {
                sceneData.Add(new Dictionary<string, object>
                {
                    { "Type", shape.GetShapeType() },
                    { "Data", shape.GetSerializableData() }
                });
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(sceneData, options);
            File.WriteAllText(filePath, json);
        }

        public static List<Shape> LoadScene(string filePath)
        {
            var shapes = new List<Shape>();

            if (!File.Exists(filePath))
                return shapes;

            string json = File.ReadAllText(filePath);
            var sceneData = JsonSerializer.Deserialize<List<Dictionary<string, object>>>(json);

            if (sceneData != null)
            {
                foreach (var shapeDict in sceneData)
                {
                    if (shapeDict.ContainsKey("Type") && shapeDict.ContainsKey("Data"))
                    {
                        string type = shapeDict["Type"].ToString() ?? "";
                        var data = shapeDict["Data"];

                        var shape = ShapeFactory.CreateShape(type);
                        if (shape != null)
                        {
                            shape.LoadFromData(data);
                            shapes.Add(shape);
                        }
                    }
                }
            }

            return shapes;
        }
    }
}