using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ManagingDataHowToAccessEditingElement : Window
    {
        public ManagingDataHowToAccessEditingElement()
        {
            this.InitializeComponent();
        }

        // >> radgridview-managing-data-how-to-access-editing-element-block_1-cs
        private void clubsGrid_PreparingCellForEdit(object sender, GridViewPreparingCellForEditEventArgs e)
        {
            if ((string)e.Column.Header == "Name")
            {
                var tb = e.EditingElement as TextBox;
                tb.TextWrapping = TextWrapping.Wrap;
            }
        }
        // << radgridview-managing-data-how-to-access-editing-element-block_1-cs

        // >> radgridview-managing-data-how-to-access-editing-element-block_2-cs
        private void clubsGrid_PreparedCellForEdit(object sender, GridViewPreparingCellForEditEventArgs e)
        {
            if ((string)e.Column.Header == "Name")
            {
                var tb = e.EditingElement as TextBox;
                tb.SelectionLength = 0;
                tb.SelectionStart = tb.Text.Length;
            }
        }
        // << radgridview-managing-data-how-to-access-editing-element-block_2-cs
    }
}