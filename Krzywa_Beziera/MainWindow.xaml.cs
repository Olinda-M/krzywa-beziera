using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Krzywa_Beziera
{
    public partial class MainWindow : Window
    {
        List<Point> controlPoints = new List<Point>();
        bool dragging = false;
        int draggedIndex = -1;
        int CurrentDegree
        {
            get
            {
                return Math.Max(0, controlPoints.Count - 1);
            }
        }
        public MainWindow()
        {
            InitializeComponent();
        }
        Point DeCasteljau(double t)
        {
            var temp = new List<Point>(controlPoints);

            for (int r = 1; r < temp.Count; r++)
            {
                for (int i = 0; i < temp.Count - r; i++)
                {
                    temp[i] = new Point(
                        (1 - t) * temp[i].X + t * temp[i + 1].X,
                        (1 - t) * temp[i].Y + t * temp[i + 1].Y
                    );
                }
            }
            return temp[0];
        }
        void Redraw()
        {
            canvas.Children.Clear();
            int deg = CurrentDegree;
            if (controlPoints.Count < deg + 1)
            {
                labelNextToMouse.Content = $"Need {deg + 1} points to draw!";
                return;
            }
            foreach (var p in controlPoints)
            {
                var el = new Ellipse()
                {
                    Width = 10,
                    Height = 10,
                    Fill = Brushes.Red
                };
                Canvas.SetLeft(el, p.X - 5);
                Canvas.SetTop(el, p.Y - 5);
                canvas.Children.Add(el);
            }
            if (controlPoints.Count < 2)
                return;
            Polyline line = new Polyline()
            {
                Stroke = Brushes.Blue,
                StrokeThickness = 2
            };

            for (double t = 0; t < 1; t += 0.01)
                line.Points.Add(DeCasteljau(t));

            line.Points.Add(controlPoints.Last());
            canvas.Children.Add(line);
        }
        private void canvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point pos = e.GetPosition(canvas);
            if (e.RightButton == MouseButtonState.Pressed)
            {
                dragging = false;
                draggedIndex = -1;
                return;  
            }
            for (int i = 0; i < controlPoints.Count; i++)
            {
                if ((controlPoints[i] - pos).Length < 10)
                {
                    dragging = true;
                    draggedIndex = i;
                    return;
                }
            }
            controlPoints.Add(pos);
            UpdateTextBox();
            Redraw();
        }
        private void canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging
                && draggedIndex >= 0
                && draggedIndex < controlPoints.Count
                && e.LeftButton == MouseButtonState.Pressed)
            {
                controlPoints[draggedIndex] = e.GetPosition(canvas);
                UpdateTextBox();
                Redraw();
            }
        }
        private void canvas_MouseUp(object sender, MouseButtonEventArgs e)
        {
            dragging = false;
            draggedIndex = -1;
        }
        private void canvas_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            dragging = false;
            draggedIndex = -1;
            e.Handled = true;
        }
        private void drawButton_Click(object sender, RoutedEventArgs e)
        {
            LoadPointsFromTextBox();
            Redraw();
        }
        private void clearButton_Click(object sender, RoutedEventArgs e)
        {
            controlPoints.Clear();
            pointsInput.Text = "";
            Redraw();
        }
        private void undoButton_Click(object sender, RoutedEventArgs e)
        {
            if (controlPoints.Count > 0)
                controlPoints.RemoveAt(controlPoints.Count - 1);

            UpdateTextBox();
            Redraw();
        }
        private void degreeBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (labelNextToMouse == null) return;

            if (int.TryParse(degreeBox.Text, out int deg))
            {
                labelNextToMouse.Content = $"Degree set to {deg}. Add {deg + 1} points.";
            }
        }
        void LoadPointsFromTextBox()
        {
            try
            {
                controlPoints.Clear();

                var pairs = pointsInput.Text.Split(';');

                foreach (var p in pairs)
                {
                    if (p.Trim().Length == 0) continue;

                    var xy = p.Split(',');
                    double x = double.Parse(xy[0]);
                    double y = double.Parse(xy[1]);
                    controlPoints.Add(new Point(x, y));
                }
            }
            catch
            {
                MessageBox.Show("Invalid format! Use: x,y; x,y; x,y ...");
            }
        }
        void UpdateTextBox()
        {
            pointsInput.Text = string.Join("; ",
                controlPoints.Select(p => $"{(int)p.X},{(int)p.Y}"));
            degreeBox.Text = CurrentDegree.ToString();
            labelNextToMouse.Content = $"Degree: {CurrentDegree}. Points: {controlPoints.Count}";
        }
    }
}
