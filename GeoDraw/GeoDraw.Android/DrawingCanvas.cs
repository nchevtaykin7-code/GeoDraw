using GeoDraw.Core.Models;
using GeoDraw.Core.Services;
using Microsoft.Maui.Graphics;
using System.Collections.Generic;
using System.Linq;
using static Android.Graphics.Drawables.ShapeDrawable;
using CorePoint = GeoDraw.Core.Models.Point;

namespace GeoDraw.Android
{
    public class DrawingCanvas : GraphicsView, IDrawable
    {
        private List<Shape> shapes;
        private string currentTool = "Line";
        private CorePoint? startPoint;
        private Shape? previewShape;
        private List<Shape> selectedShapes;

        private float scale = 1.0f;
        private float offsetX = 0f;
        private float offsetY = 0f;

        private CorePoint? lastPinchPoint1;
        private CorePoint? lastPinchPoint2;
        private float initialPinchDistance = 0f;

        public DrawingCanvas()
        {
            shapes = new List<Shape>();
            selectedShapes = new List<Shape>();
            Drawable = this;

            StartInteraction += OnStartInteraction;
            DragInteraction += OnDragInteraction;
            EndInteraction += OnEndInteraction;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Colors.White;
            canvas.FillRectangle(dirtyRect);

            canvas.SaveState();
            canvas.Scale(scale, scale);
            canvas.Translate(offsetX, offsetY);

            foreach (var shape in shapes)
            {
                DrawShape(canvas, shape);
            }

            if (previewShape != null)
            {
                DrawShape(canvas, previewShape);
            }

            canvas.RestoreState();
        }

        private void DrawShape(ICanvas canvas, Shape shape)
        {
            canvas.StrokeColor = shape.IsSelected ? Colors.Red : Colors.Black;
            canvas.StrokeSize = shape.IsSelected ? 3 : 2;

            if (shape is LineShape line)
            {
                canvas.DrawLine((float)line.Start.X, (float)line.Start.Y, (float)line.End.X, (float)line.End.Y);
            }
            else if (shape is RectangleShape rect)
            {
                canvas.DrawRectangle((float)rect.TopLeft.X, (float)rect.TopLeft.Y, (float)rect.Width, (float)rect.Height);
            }
            else if (shape is CircleShape circle)
            {
                canvas.DrawCircle((float)circle.Center.X, (float)circle.Center.Y, (float)circle.Radius);
            }
            else if (shape is GroupShape group)
            {
                foreach (var child in group.GetChildren())
                {
                    DrawShape(canvas, child);
                }

                if (shape.IsSelected)
                {
                    canvas.StrokeColor = Colors.Blue;
                    canvas.StrokeDashPattern = new float[] { 5, 5 };
                    var bounds = GetGroupBounds(group);
                    if (bounds != null)
                    {
                        canvas.DrawRectangle((float)bounds.Value.X, (float)bounds.Value.Y,
                                            (float)bounds.Value.Width, (float)bounds.Value.Height);
                    }
                    canvas.StrokeDashPattern = null;
                }
            }
        }

        private (double X, double Y, double Width, double Height)? GetGroupBounds(GroupShape group)
        {
            var children = group.GetChildren();
            if (children.Count == 0) return null;

            double minX = double.MaxValue, minY = double.MaxValue;
            double maxX = double.MinValue, maxY = double.MinValue;

            foreach (var child in children)
            {
                if (child is LineShape line)
                {
                    minX = Math.Min(minX, Math.Min(line.Start.X, line.End.X));
                    minY = Math.Min(minY, Math.Min(line.Start.Y, line.End.Y));
                    maxX = Math.Max(maxX, Math.Max(line.Start.X, line.End.X));
                    maxY = Math.Max(maxY, Math.Max(line.Start.Y, line.End.Y));
                }
                else if (child is RectangleShape rect)
                {
                    minX = Math.Min(minX, rect.TopLeft.X);
                    minY = Math.Min(minY, rect.TopLeft.Y);
                    maxX = Math.Max(maxX, rect.TopLeft.X + rect.Width);
                    maxY = Math.Max(maxY, rect.TopLeft.Y + rect.Height);
                }
                else if (child is CircleShape circle)
                {
                    minX = Math.Min(minX, circle.Center.X - circle.Radius);
                    minY = Math.Min(minY, circle.Center.Y - circle.Radius);
                    maxX = Math.Max(maxX, circle.Center.X + circle.Radius);
                    maxY = Math.Max(maxY, circle.Center.Y + circle.Radius);
                }
            }

            return (minX, minY, maxX - minX, maxY - minY);
        }

        private void OnStartInteraction(object? sender, TouchEventArgs e)
        {
            if (e.Touches == null || e.Touches.Length == 0) return;
            var touchPoint = e.Touches[0];

            if (e.Touches.Length == 2)
            {
                lastPinchPoint1 = new CorePoint(e.Touches[0].X, e.Touches[0].Y);
                lastPinchPoint2 = new CorePoint(e.Touches[1].X, e.Touches[1].Y);
                initialPinchDistance = (float)lastPinchPoint1.DistanceTo(lastPinchPoint2);
                return;
            }

            var logicalPoint = ScreenToLogical(touchPoint.X, touchPoint.Y);
            startPoint = new CorePoint(logicalPoint.X, logicalPoint.Y);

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

        private void OnDragInteraction(object? sender, TouchEventArgs e)
        {
            if (startPoint == null) return;
            if (e.Touches == null || e.Touches.Length == 0) return;
            var touchPoint = e.Touches[0];

            if (e.Touches.Length == 2)
            {
                var p1 = new CorePoint(e.Touches[0].X, e.Touches[0].Y);
                var p2 = new CorePoint(e.Touches[1].X, e.Touches[1].Y);
                float currentDistance = (float)p1.DistanceTo(p2);

                if (initialPinchDistance > 0)
                {
                    float scaleFactor = currentDistance / initialPinchDistance;
                    scale = Math.Clamp(scale * scaleFactor, 0.1f, 10.0f);
                    initialPinchDistance = currentDistance;
                    Invalidate();
                }
                return;
            }

            var logicalPoint = ScreenToLogical(touchPoint.X, touchPoint.Y);
            var currentPoint = new CorePoint(logicalPoint.X, logicalPoint.Y);

            switch (currentTool.ToLower())
            {
                case "line":
                    previewShape = ShapeFactory.CreateShape("line",
                        startPoint.X, startPoint.Y,
                        currentPoint.X, currentPoint.Y);
                    break;

                case "rectangle":
                    double width = currentPoint.X - startPoint.X;
                    double height = currentPoint.Y - startPoint.Y;
                    previewShape = ShapeFactory.CreateShape("rectangle",
                        startPoint.X, startPoint.Y, width, height);
                    break;

                case "circle":
                    double radius = startPoint.DistanceTo(currentPoint);
                    previewShape = ShapeFactory.CreateShape("circle",
                        startPoint.X, startPoint.Y, radius);
                    break;
            }

            Invalidate();
        }

        private void OnEndInteraction(object? sender, TouchEventArgs e)
        {
            if (startPoint == null || previewShape == null)
            {
                startPoint = null;
                previewShape = null;
                return;
            }

            shapes.Add(previewShape);

            previewShape = null;
            startPoint = null;
            lastPinchPoint1 = null;
            lastPinchPoint2 = null;
            initialPinchDistance = 0f;

            Invalidate();
        }

        private (double X, double Y) ScreenToLogical(double screenX, double screenY)
        {
            double logicalX = (screenX / scale) - offsetX;
            double logicalY = (screenY / scale) - offsetY;
            return (logicalX, logicalY);
        }

        public void SetCurrentTool(string tool)
        {
            currentTool = tool;
        }

        public void GroupSelectedShapes()
        {
            if (selectedShapes.Count < 2) return;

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

        public void UngroupSelectedShapes()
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

        public List<Shape> GetShapes() => shapes;

        public void SetShapes(List<Shape> newShapes)
        {
            shapes = newShapes;
            selectedShapes.Clear();
            Invalidate();
        }

        public void ClearShapes()
        {
            shapes.Clear();
            selectedShapes.Clear();
            Invalidate();
        }
    }
}