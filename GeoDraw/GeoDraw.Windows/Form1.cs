using GeoDraw.Core.Models;
using GeoDraw.Core.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace GeoDraw.Windows
{
    public partial class Form1 : Form
    {
        // ЭТАП 4: Полиморфизм - единый список для всех фигур
        private List<Shape> shapes;
        private string currentTool = "Line";
        private GeoDraw.Core.Models.Point? startPoint;
        private Shape? previewShape;
        private List<Shape> selectedShapes;

        // ЭТАП 8: Масштабирование
        private float scale = 1.0f;
        private float offsetX = 0f;
        private float offsetY = 0f;

        // ЭТАП 5: Double Buffering (устранение мерцания)
        // В WinForms включается через DoubleBuffered = true
        private BufferedGraphics? bufferedGraphics;
        private BufferedGraphicsContext context;

        public Form1()
        {
            InitializeComponent();

            shapes = new List<Shape>();
            selectedShapes = new List<Shape>();

            // ЭТАП 5: Включаем double buffering для плавной отрисовки
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);

            context = BufferedGraphicsManager.Current;
            UpdateBuffer();

            this.Resize += (s, e) => UpdateBuffer();
        }

        private void UpdateBuffer()
        {
            if (this.Width > 0 && this.Height > 0)
            {
                context.MaximumBuffer = new Size(this.Width + 1, this.Height + 1);
                bufferedGraphics = context.Allocate(this.CreateGraphics(), new Rectangle(0, 0, this.Width, this.Height));
            }
        }

        // ЭТАП 2: Отрисовка всех фигур
        protected override void OnPaint(PaintEventArgs e)
        {
            if (bufferedGraphics == null) return;

            Graphics g = bufferedGraphics.Graphics;
            g.Clear(Color.White);

            // ЭТАП 8: Применение трансформации (зум)
            g.ScaleTransform(scale, scale);
            g.TranslateTransform(offsetX, offsetY);

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // ЭТАП 4: Полиморфизм - вызов Draw() для каждой фигуры
            foreach (var shape in shapes)
            {
                DrawShape(g, shape);
            }

            if (previewShape != null)
            {
                DrawShape(g, previewShape);
            }

            bufferedGraphics.Render(e.Graphics);
        }

        private void DrawShape(Graphics g, Shape shape)
        {
            Pen pen = new Pen(shape.IsSelected ? Color.Red : Color.Black, shape.IsSelected ? 3 : 2);

            if (shape is LineShape line)
            {
                g.DrawLine(pen, (float)line.Start.X, (float)line.Start.Y, (float)line.End.X, (float)line.End.Y);
            }
            else if (shape is RectangleShape rect)
            {
                g.DrawRectangle(pen, (float)rect.TopLeft.X, (float)rect.TopLeft.Y, (float)rect.Width, (float)rect.Height);
            }
            else if (shape is CircleShape circle)
            {
                float diameter = (float)(circle.Radius * 2);
                g.DrawEllipse(pen, (float)(circle.Center.X - circle.Radius), (float)(circle.Center.Y - circle.Radius), diameter, diameter);
            }
            else if (shape is GroupShape group)
            {
                foreach (var child in group.GetChildren())
                {
                    DrawShape(g, child);
                }

                if (shape.IsSelected)
                {
                    pen.DashStyle = DashStyle.Dash;
                    pen.Color = Color.Blue;
                    var bounds = GetGroupBounds(group);
                    if (bounds.HasValue)
                    {
                        g.DrawRectangle(pen, bounds.Value.X, bounds.Value.Y, bounds.Value.Width, bounds.Value.Height);
                    }
                }
            }

            pen.Dispose();
        }

        private RectangleF? GetGroupBounds(GroupShape group)
        {
            var children = group.GetChildren();
            if (children.Count == 0) return null;

            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;

            foreach (var child in children)
            {
                if (child is LineShape line)
                {
                    minX = Math.Min(minX, (float)Math.Min(line.Start.X, line.End.X));
                    minY = Math.Min(minY, (float)Math.Min(line.Start.Y, line.End.Y));
                    maxX = Math.Max(maxX, (float)Math.Max(line.Start.X, line.End.X));
                    maxY = Math.Max(maxY, (float)Math.Max(line.Start.Y, line.End.Y));
                }
                else if (child is RectangleShape rect)
                {
                    minX = Math.Min(minX, (float)rect.TopLeft.X);
                    minY = Math.Min(minY, (float)rect.TopLeft.Y);
                    maxX = Math.Max(maxX, (float)(rect.TopLeft.X + rect.Width));
                    maxY = Math.Max(maxY, (float)(rect.TopLeft.Y + rect.Height));
                }
                else if (child is CircleShape circle)
                {
                    minX = Math.Min(minX, (float)(circle.Center.X - circle.Radius));
                    minY = Math.Min(minY, (float)(circle.Center.Y - circle.Radius));
                    maxX = Math.Max(maxX, (float)(circle.Center.X + circle.Radius));
                    maxY = Math.Max(maxY, (float)(circle.Center.Y + circle.Radius));
                }
            }

            return new RectangleF(minX, minY, maxX - minX, maxY - minY);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            // ЭТАП 8: Преобразование экранных координат в логические
            var logicalPoint = ScreenToLogical(e.X, e.Y);
            startPoint = new GeoDraw.Core.Models.Point(logicalPoint.X, logicalPoint.Y);

            // Проверка выделения существующих фигур
            bool shapeSelected = false;
            foreach (var shape in shapes)
            {
                if (shape.ContainsPoint(startPoint))
                {
                    if (!selectedShapes.Contains(shape))
                    {
                        selectedShapes.Clear();
                        selectedShapes.Add(shape);
                        shape.IsSelected = true;
                    }
                    shapeSelected = true;
                    break;
                }
            }

            if (!shapeSelected)
            {
                foreach (var shape in selectedShapes)
                    shape.IsSelected = false;
                selectedShapes.Clear();
            }

            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (startPoint == null || e.Button != MouseButtons.Left) return;

            var logicalPoint = ScreenToLogical(e.X, e.Y);
            var currentPoint = new GeoDraw.Core.Models.Point(logicalPoint.X, logicalPoint.Y);

            // ЭТАП 4: Использование Factory для создания фигур
            switch (currentTool.ToLower())
            {
                case "line":
                    previewShape = ShapeFactory.CreateShape("line", startPoint.X, startPoint.Y, currentPoint.X, currentPoint.Y);
                    break;

                case "rectangle":
                    double width = currentPoint.X - startPoint.X;
                    double height = currentPoint.Y - startPoint.Y;
                    previewShape = ShapeFactory.CreateShape("rectangle", startPoint.X, startPoint.Y, width, height);
                    break;

                case "circle":
                    double radius = startPoint.DistanceTo(currentPoint);
                    previewShape = ShapeFactory.CreateShape("circle", startPoint.X, startPoint.Y, radius);
                    break;
            }

            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (startPoint != null && previewShape != null)
            {
                shapes.Add(previewShape);
                previewShape = null;
            }

            startPoint = null;
            Invalidate();
        }

        // ЭТАП 8: Преобразование координат
        private (double X, double Y) ScreenToLogical(int screenX, int screenY)
        {
            double logicalX = (screenX / scale) - offsetX;
            double logicalY = (screenY / scale) - offsetY;
            return (logicalX, logicalY);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            // ЭТАП 8: Зум колесом мыши
            float oldScale = scale;
            scale += e.Delta > 0 ? 0.1f : -0.1f;
            scale = Math.Clamp(scale, 0.1f, 10.0f);

            Invalidate();
        }

        // UI обработчики (кнопки будут созданы в Form1.Designer.cs)
        private void BtnLine_Click(object sender, EventArgs e)
        {
            currentTool = "Line";
        }

        private void BtnRectangle_Click(object sender, EventArgs e)
        {
            currentTool = "Rectangle";
        }

        private void BtnCircle_Click(object sender, EventArgs e)
        {
            currentTool = "Circle";
        }

        // ЭТАП 7: Группировка
        private void BtnGroup_Click(object sender, EventArgs e)
        {
            if (selectedShapes.Count < 2)
            {
                MessageBox.Show("Выберите 2+ фигуры для группировки");
                return;
            }

            var group = new GroupShape();
            foreach (var shape in selectedShapes)
            {
                shape.IsSelected = false;
                shapes.Remove(shape);
                group.Add(shape);
            }

            shapes.Add(group);
            selectedShapes.Clear();
            Invalidate();
        }

        // ЭТАП 7: Разгруппировка
        private void BtnUngroup_Click(object sender, EventArgs e)
        {
            var groupsToUngroup = selectedShapes.OfType<GroupShape>().ToList();

            foreach (var group in groupsToUngroup)
            {
                var children = group.GetChildren();
                shapes.Remove(group);
                selectedShapes.Remove(group);

                foreach (var child in children)
                {
                    shapes.Add(child);
                }
            }

            Invalidate();
        }

        // ЭТАП 6+9: Сохранение сцены
        private void BtnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "GeoDraw файлы (*.geo)|*.geo",
                DefaultExt = "geo"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                SceneSerializer.SaveScene(shapes, sfd.FileName);
                MessageBox.Show("Сцена сохранена!");
            }
        }

        // ЭТАП 9: Загрузка сцены
        private void BtnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "GeoDraw файлы (*.geo)|*.geo"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                shapes = SceneSerializer.LoadScene(ofd.FileName);
                selectedShapes.Clear();
                Invalidate();
                MessageBox.Show("Сцена загружена!");
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            shapes.Clear();
            selectedShapes.Clear();
            Invalidate();
        }
    }
}