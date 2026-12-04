using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Telerik.Windows.DragDrop;

namespace WpfApplication.SamplesCS.DragDropManagerCode.HowToHowtoSetDragvisualoffsetNs
{
    public partial class MainWindow : Window
    {
        // >> dragdropmanager-how-to-howto-set-dragvisualoffset-example_2_setting_dragvisualoffset-cs
        public MainWindow()
        {
            InitializeComponent();
            DragDropManager.AddDragInitializeHandler(this.element, OnElementDragInitialize);
        }

        private void OnElementDragInitialize(object sender, DragInitializeEventArgs e)
        {
            e.AllowedEffects = DragDropEffects.All;
            e.DragVisual = new TextBlock() { Text = "Dragging...", Background = Brushes.Bisque };

            e.DragVisualOffset = new Point(e.RelativeStartPoint.X - 25, e.RelativeStartPoint.Y - 25);
        }
        // << dragdropmanager-how-to-howto-set-dragvisualoffset-example_2_setting_dragvisualoffset-cs

    }
}