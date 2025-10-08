using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace WpfDrawShapes
{
    public enum DrawMode
    {
        Line,
        Circle,
        Square
    }

    public partial class MainWindow : Window
    {
        private Point startPoint;
        private Shape? previewShape = null; // допускаем null
        private DrawMode currentMode = DrawMode.Line;

        public MainWindow()
        {
            InitializeComponent(); // обязательно для WPF

            btnLine.Click += (s, e) => currentMode = DrawMode.Line;
            btnCircle.Click += (s, e) => currentMode = DrawMode.Circle;
            btnSquare.Click += (s, e) => currentMode = DrawMode.Square;
            btnClear.Click += (s, e) => drawingCanvas.Children.Clear();

            drawingCanvas.MouseLeftButtonDown += Canvas_MouseLeftButtonDown;
            drawingCanvas.MouseMove += Canvas_MouseMove;
            drawingCanvas.MouseLeftButtonUp += Canvas_MouseLeftButtonUp;
        }

        private void Canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            startPoint = e.GetPosition(drawingCanvas);

            switch (currentMode)
            {
                case DrawMode.Line:
                    previewShape = new Line
                    {
                        Stroke = Brushes.Black,
                        StrokeThickness = 2,
                        X1 = startPoint.X,
                        Y1 = startPoint.Y,
                        X2 = startPoint.X,
                        Y2 = startPoint.Y,
                        StrokeDashArray = new DoubleCollection() { 2 }
                    };
                    break;

                case DrawMode.Circle:
                    previewShape = new Ellipse
                    {
                        Stroke = Brushes.Black,
                        StrokeThickness = 2,
                        StrokeDashArray = new DoubleCollection() { 2 }
                    };
                    Canvas.SetLeft(previewShape, startPoint.X);
                    Canvas.SetTop(previewShape, startPoint.Y);
                    break;

                case DrawMode.Square:
                    previewShape = new Rectangle
                    {
                        Stroke = Brushes.Black,
                        StrokeThickness = 2,
                        StrokeDashArray = new DoubleCollection() { 2 }
                    };
                    Canvas.SetLeft(previewShape, startPoint.X);
                    Canvas.SetTop(previewShape, startPoint.Y);
                    break;
            }

            drawingCanvas.Children.Add(previewShape);
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (previewShape == null) return;

            Point currentPoint = e.GetPosition(drawingCanvas);

            switch (currentMode)
            {
                case DrawMode.Line:
                    Line line = (Line)previewShape;
                    line.X2 = currentPoint.X;
                    line.Y2 = currentPoint.Y;
                    break;

                case DrawMode.Circle:
                    double width = Math.Abs(currentPoint.X - startPoint.X);
                    double height = Math.Abs(currentPoint.Y - startPoint.Y);
                    Canvas.SetLeft(previewShape, Math.Min(startPoint.X, currentPoint.X));
                    Canvas.SetTop(previewShape, Math.Min(startPoint.Y, currentPoint.Y));
                    ((Ellipse)previewShape).Width = width;
                    ((Ellipse)previewShape).Height = height;
                    break;

                case DrawMode.Square:
                    double side = Math.Min(Math.Abs(currentPoint.X - startPoint.X), Math.Abs(currentPoint.Y - startPoint.Y));
                    double sx = currentPoint.X < startPoint.X ? startPoint.X - side : startPoint.X;
                    double sy = currentPoint.Y < startPoint.Y ? startPoint.Y - side : startPoint.Y;
                    Canvas.SetLeft(previewShape, sx);
                    Canvas.SetTop(previewShape, sy);
                    ((Rectangle)previewShape).Width = side;
                    ((Rectangle)previewShape).Height = side;
                    break;
            }
        }

        private void Canvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (previewShape != null)
            {
                previewShape.StrokeDashArray = null; // делаем сплошной
                previewShape = null; // сбрасываем для следующей фигуры
            }
        }
    }
}