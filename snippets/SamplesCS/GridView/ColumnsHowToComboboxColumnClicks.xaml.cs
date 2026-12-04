using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsHowToComboboxColumnClicks : Window
    {
        public ColumnsHowToComboboxColumnClicks()
        {
            this.InitializeComponent();
        }

        // >> radgridview-columns-how-to-combobox-column-clicks-example_2_handling_the_preparingcellforedit_event-cs
        private void GridView_PreparingCellForEdit(object sender, GridViewPreparingCellForEditEventArgs e)
        {
            var comboBox = e.EditingElement as RadComboBox;
            if (comboBox != null)
            {
                comboBox.OpenDropDownOnFocus = true;
            }
        }
        // << radgridview-columns-how-to-combobox-column-clicks-example_2_handling_the_preparingcellforedit_event-cs

        // >> radgridview-columns-how-to-combobox-column-clicks-example_3_handling_the_preparedcellforedit_event-cs
        private void GridView_PreparedCellForEdit(object sender, GridViewPreparingCellForEditEventArgs e)
        {
            var comboBox = e.EditingElement as RadComboBox;
            if (comboBox != null)
            {
                comboBox.SelectionChanged += (s, a) =>
                {
                    if (a.AddedItems.Count > 0)
                    {
                        (a.OriginalSource as RadComboBox).ParentOfType<GridViewCell>().CommitEdit();
                    }
                };
            }
        }
        // << radgridview-columns-how-to-combobox-column-clicks-example_3_handling_the_preparedcellforedit_event-cs
    }
}