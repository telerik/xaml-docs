using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class TroubleshootingBlankCells : Window
    {
        public TroubleshootingBlankCells()
        {
            this.InitializeComponent();            
        }

        // >> radgridview-troubleshooting-blank-cells-example_4_setting_the_itemssource_of_gridviewcomboboxcolumn_programmatically-cs
        private void gridView_DataLoaded(object sender, EventArgs e)
        {
            (this.radGridView.Columns["Category"] as GridViewComboBoxColumn).ItemsSource = GetCategories();
        }
        // << radgridview-troubleshooting-blank-cells-example_4_setting_the_itemssource_of_gridviewcomboboxcolumn_programmatically-cs

        public IEnumerable GetCategories()
        {
            throw new NotImplementedException();
        }
    }
}