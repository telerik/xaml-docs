using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ColumnsHowToCheckboxColumnClicks : Window
    {
        public ColumnsHowToCheckboxColumnClicks()
        {
            this.InitializeComponent();
        }

        // >> radgridview-columns-how-to-checkbox-column-clicks-1_clicks_solution-cs
        private void gridView_AutoGeneratingColumn(object sender, GridViewAutoGeneratingColumnEventArgs e)
        {
            var dataColumn = e.Column as GridViewDataColumn;

            if (dataColumn != null)
            {
                if (dataColumn.UniqueName.ToString() == "IsChampion")
                {
                    // create GridViewCheckBoxColumn
                    GridViewCheckBoxColumn newColumn = new GridViewCheckBoxColumn();
                    newColumn.DataMemberBinding = dataColumn.DataMemberBinding;
                    newColumn.Header = dataColumn.Header;
                    newColumn.UniqueName = dataColumn.UniqueName;
                    newColumn.EditTriggers = Telerik.Windows.Controls.GridView.GridViewEditTriggers.CellClick;
                    newColumn.AutoSelectOnEdit = true;
                    e.Column = newColumn;
                }
            }
        }
        // << radgridview-columns-how-to-checkbox-column-clicks-1_clicks_solution-cs
    }
}