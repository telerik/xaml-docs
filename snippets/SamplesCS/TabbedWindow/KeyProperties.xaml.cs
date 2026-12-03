using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.TabControl;
using Telerik.Windows.Controls.TabbedWindow.DragDrop;

namespace WpfApplication.SamplesCS.TabbedWindow
{
    public partial class KeyProperties : Window
    {
        public KeyProperties()
        {
            this.InitializeComponent();
        }

        private RadTabbedWindow tabbedWindow = new RadTabbedWindow();

        private void Block5Method()
        {
            // >> radtabbedwindow-key-properties-block_5-cs
            tabbedWindow.ItemWidth = 120;
            tabbedWindow.ItemMinWidth = 80;
            // << radtabbedwindow-key-properties-block_5-cs
        }

        private void Block7Method()
        {
            // >> radtabbedwindow-key-properties-block_7-cs
            tabbedWindow.DragDropMode = DragDropMode.Reorder;
            // << radtabbedwindow-key-properties-block_7-cs
        }

        private void Block9Method()
        {
            // >> radtabbedwindow-key-properties-block_9-cs
            tabbedWindow.ScrollMode = TabControlScrollMode.Viewport;
            // << radtabbedwindow-key-properties-block_9-cs
        }

        private void Block11Method()
        {
            // >> radtabbedwindow-key-properties-block_11-cs
            tabbedWindow.AddButtonVisibility = Visibility.Collapsed;
            // << radtabbedwindow-key-properties-block_11-cs
        }

        private void Block13Method()
        {
            // >> radtabbedwindow-key-properties-block_13-cs
            tabbedWindow.SelectedItemRemoveBehaviour = SelectedItemRemoveBehaviour.SelectLast;
            // << radtabbedwindow-key-properties-block_13-cs
        }

        private void Block15Method()
        {
            // >> radtabbedwindow-key-properties-block_15-cs
            tabbedWindow.IsContentPreserved = true;
            // << radtabbedwindow-key-properties-block_15-cs
        }

    }
}