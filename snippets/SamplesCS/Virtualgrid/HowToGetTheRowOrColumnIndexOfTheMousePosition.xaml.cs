using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using System.Linq;
using Telerik.Windows.Controls.VirtualGrid;

namespace WpfApplication.SamplesCS.Virtualgrid
{
    public partial class HowToGetTheRowOrColumnIndexOfTheMousePosition : Window
    {
        public HowToGetTheRowOrColumnIndexOfTheMousePosition()
        {
            this.InitializeComponent();
        }

        private class MouseRightButtonDownExample1
        {
            private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

            // >> radvirtualgrid-how-to-get-the-row-or-column-index-of-the-mouse-position-block_1-cs
            private void VirtualGrid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
            {
                var border = e.OriginalSource as Telerik.Windows.Controls.VirtualGrid.CanvasInputBorder;
                var columnIndex = this.VirtualGrid.GetColumnIndexAtMousePosition(border);
                var rowIndex = this.VirtualGrid.GetRowIndexAtMousePosition(border);
            }
            // << radvirtualgrid-how-to-get-the-row-or-column-index-of-the-mouse-position-block_1-cs
        }

        private class MouseRightButtonDownExample2
        {
            private RadVirtualGrid VirtualGrid = new RadVirtualGrid();

            // >> radvirtualgrid-how-to-get-the-row-or-column-index-of-the-mouse-position-block_2-cs
            private void VirtualGrid_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
            {
                var border = e.OriginalSource as Telerik.Windows.Controls.VirtualGrid.CanvasInputBorder;
                if (border == null)
                {
                    var element = e.OriginalSource as FrameworkElement;
                    var panel = element.ParentOfType<VirtualizingCanvasBase>();
                    border = panel.ChildrenOfType<CanvasInputBorder>().FirstOrDefault();
                }

                var columnIndex = this.VirtualGrid.GetColumnIndexAtMousePosition(border);
                var rowIndex = this.VirtualGrid.GetRowIndexAtMousePosition(border);
            }
            // << radvirtualgrid-how-to-get-the-row-or-column-index-of-the-mouse-position-block_2-cs
        }

    }
}