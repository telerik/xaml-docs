using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsHowToAddButtonColumn : Window
    {
        private RadGridView clubsGrid;
        public ColumnsHowToAddButtonColumn()
        {
            this.InitializeComponent();
        }        

        // >> radgridview-columns-how-to-add-button-column-define_the_custom_column_in_code_behind-cs
        private void clubsGrid_DataLoaded(object sender, EventArgs e)
        {
            this.clubsGrid.Columns.Add(new MyButtonColumn()
            {
                Header = "Delete"
            });
        }
        // << radgridview-columns-how-to-add-button-column-define_the_custom_column_in_code_behind-cs
    }

    // >> radgridview-columns-how-to-add-button-column-override_the_createcellelement_method-cs
    public class MyButtonColumn : Telerik.Windows.Controls.GridViewColumn
    {
        public override FrameworkElement CreateCellElement(GridViewCell cell, object dataItem)
        {
            RadButton button = cell.Content as RadButton;

            if (button == null)
            {
                button = new RadButton();
                button.Content = "Delete";
                button.Command = RadGridViewCommands.Delete;
                button.CommandParameter = dataItem;
            }

            return button;
        }
    }
    // << radgridview-columns-how-to-add-button-column-override_the_createcellelement_method-cs
}