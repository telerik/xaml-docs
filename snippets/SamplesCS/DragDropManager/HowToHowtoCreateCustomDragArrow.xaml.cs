using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Telerik.Windows.DragDrop;

namespace WpfApplication.SamplesCS.DragDropManagerCode
{
    public partial class HowToHowtoCreateCustomDragArrow : Window
    {
        public HowToHowtoCreateCustomDragArrow()
        {
            this.InitializeComponent();
        }
    }

    // >> dragdropmanager-how-to-howto-create-custom-drag-arrow-example_1_creating_custom_arrow_visual-cs
    public sealed class ArrowShape : Shape
    {
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
        public double HeadWidth { get; set; }
        public double HeadHeight { get; set; }

        private static Tuple<Point, Point> GetArrowPoints(Point startPoint, Point endPoint, double arrowWidth, double arrowHeight)
        {
            arrowHeight = arrowHeight / 2;
            double theta = Math.Atan2(startPoint.Y - endPoint.Y, startPoint.X - endPoint.X);
            double sint = Math.Round(Math.Sin(theta), 2);
            double cost = Math.Round(Math.Cos(theta), 2);
            Point leftPoint = new Point(endPoint.X + ((arrowWidth * cost) - (arrowHeight * sint)), endPoint.Y + ((arrowWidth * sint) + (arrowHeight * cost)));
            Point rightPoint = new Point(endPoint.X + ((arrowWidth * cost) + (arrowHeight * sint)), endPoint.Y - ((arrowHeight * cost) - (arrowWidth * sint)));
            return new Tuple<Point, Point>(leftPoint, rightPoint);
        }

        public void UpdateGeometry()
        {
            this.InvalidateVisual();
        }

        protected override Geometry DefiningGeometry
        {
            get { return this.CreateArrowGeometry(); }
        }

        private StreamGeometry CreateArrowGeometry()
        {
            StreamGeometry geometry = new StreamGeometry() { FillRule = FillRule.EvenOdd };
            using (StreamGeometryContext context = geometry.Open())
            {
                Point startPoint = new Point(X1, this.Y1);
                Point endPoint = new Point(X2, this.Y2);
                Tuple<Point, Point> arrowPoints = GetArrowPoints(startPoint, endPoint, this.HeadWidth, this.HeadHeight);
                Point leftPoint = arrowPoints.Item1;
                Point rightPoint = arrowPoints.Item2;
                context.BeginFigure(startPoint, true, false);
                context.LineTo(endPoint, true, true);
                context.LineTo(leftPoint, true, true);
                context.LineTo(endPoint, true, true);
                context.LineTo(rightPoint, true, true);
            }
            geometry.Freeze();
            return geometry;
        }
    }
    // << dragdropmanager-how-to-howto-create-custom-drag-arrow-example_1_creating_custom_arrow_visual-cs

    // >> dragdropmanager-how-to-howto-create-custom-drag-arrow-example_2_creating_the_dragdrop_attached_behavior_that_updates_the_arrow_visual-cs
    public static class DragDropManagerUtilities
    {
        private const double dragStartThreshold = 5;
        private static readonly Point EndPointOffset = new Point(3, 3);
        private static bool allowDropCache;
        private static Popup arrowContainer;
        private static ArrowShape arrowVisual;
        private static FrameworkElement rootVisual;

        static DragDropManagerUtilities()
        {
            rootVisual = Application.Current.MainWindow;

            arrowVisual = new ArrowShape();
            arrowVisual.HeadHeight = 10;
            arrowVisual.HeadWidth = 10;
            arrowVisual.Stroke = Brushes.RoyalBlue;
            arrowVisual.StrokeThickness = 3;

            arrowContainer = new Popup();
            arrowContainer.AllowsTransparency = true;
            arrowContainer.Placement = System.Windows.Controls.Primitives.PlacementMode.Relative;
            arrowContainer.PlacementTarget = rootVisual;
            arrowContainer.Child = arrowVisual;

            DragDropManager.AddDragOverHandler(rootVisual, OnWindowDragOver, true);
        }

        public static readonly DependencyProperty ShowArrowDragCueProperty =
            DependencyProperty.RegisterAttached(
                "ShowArrowDragCue",
                typeof(bool),
                typeof(DragDropManagerUtilities),
                new PropertyMetadata(false, OnShowArrowDragCueChanged));

        public static bool GetShowArrowDragCue(DependencyObject obj)
        {
            return (bool)obj.GetValue(ShowArrowDragCueProperty);
        }

        public static void SetShowArrowDragCue(DependencyObject obj, bool value)
        {
            obj.SetValue(ShowArrowDragCueProperty, value);
        }

        private static void OnShowArrowDragCueChanged(DependencyObject target, DependencyPropertyChangedEventArgs args)
        {
            var element = (FrameworkElement)target;
            if ((bool)args.NewValue)
            {
                DragDropManager.AddDragInitializeHandler(element, OnElementDragInitialize, true);
                DragDropManager.AddDragDropCompletedHandler(element, OnElementDragDropCompleted, true);
                element.Unloaded += OnElementUnloaded;
            }
            else
            {
                UnsubscribeFromEvents(element);
            }
        }

        private static void OnElementDragInitialize(object sender, DragInitializeEventArgs e)
        {
            arrowContainer.Width = rootVisual.ActualWidth;
            arrowContainer.Height = rootVisual.ActualHeight;
            var position = Mouse.GetPosition(rootVisual);
            arrowVisual.X1 = arrowVisual.X2 = position.X;
            arrowVisual.Y1 = arrowVisual.Y2 = position.Y;

            allowDropCache = rootVisual.AllowDrop;
            rootVisual.AllowDrop = true;
        }

        private static void OnElementDragDropCompleted(object sender, DragDropCompletedEventArgs e)
        {
            arrowContainer.IsOpen = false;
            rootVisual.AllowDrop = allowDropCache;
        }

        private static void OnWindowDragOver(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            if (e.AllowedEffects != DragDropEffects.None)
            {
                var position = e.GetPosition(rootVisual) - EndPointOffset;
                arrowVisual.X2 = position.X;
                arrowVisual.Y2 = position.Y;
                arrowVisual.UpdateGeometry();

                if (!arrowContainer.IsOpen &&
                    GetDistance(arrowVisual.X1, arrowVisual.Y1, arrowVisual.X2, arrowVisual.Y2) >= dragStartThreshold)
                {
                    arrowContainer.IsOpen = true;
                }
            }
        }

        private static void UnsubscribeFromEvents(FrameworkElement element)
        {
            DragDropManager.RemoveDragInitializeHandler(element, OnElementDragInitialize);
            DragDropManager.RemoveDragDropCompletedHandler(element, OnElementDragDropCompleted);
            element.Unloaded -= OnElementUnloaded;
        }

        private static void OnElementUnloaded(object sender, RoutedEventArgs e)
        {
            UnsubscribeFromEvents((FrameworkElement)sender);
        }

        private static double GetDistance(double x1, double y1, double x2, double y2)
        {
            return Point.Subtract(new Point(x2, y2), new Point(x1, y1)).Length;
        }
    }
    // << dragdropmanager-how-to-howto-create-custom-drag-arrow-example_2_creating_the_dragdrop_attached_behavior_that_updates_the_arrow_visual-cs

    public partial class MyUserControl
    {
        public Border border1 = new Border();
        public Border border2 = new Border();

        private void InitializeComponent()
        {
        }
    }

    // >> dragdropmanager-how-to-howto-create-custom-drag-arrow-example_4_implementing_a_basic_drag_drop_logic_between_the_border_elements-cs
    public partial class MyUserControl : UserControl
    {
        public MyUserControl()
        {
            InitializeComponent();
            DragDropManager.AddDragInitializeHandler(this.border1, OnBorderDragInitialize);
            DragDropManager.AddDropHandler(this.border2, OnBorderDrop);
        }

        private void OnBorderDragInitialize(object sender, DragInitializeEventArgs e)
        {
            e.AllowedEffects = DragDropEffects.All;
            e.DragVisual = new TextBlock() { Text = "Dragging.." };
        }

        private void OnBorderDrop(object sender, Telerik.Windows.DragDrop.DragEventArgs e)
        {
            MessageBox.Show("Dropped.");
        }
    }
    // << dragdropmanager-how-to-howto-create-custom-drag-arrow-example_4_implementing_a_basic_drag_drop_logic_between_the_border_elements-cs

}