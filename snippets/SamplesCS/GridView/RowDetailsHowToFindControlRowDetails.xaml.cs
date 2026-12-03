using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.GridView;
using System.Collections;
using System;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class RowDetailsHowToFindControlRowDetails : Window
    {
        public RowDetailsHowToFindControlRowDetails()
        {
            this.InitializeComponent();
        }

        // >> radgridview-row-details-how-to-find-control-row-details-block_3-cs
        private void gridView_LoadingRowDetails(object sender, GridViewRowDetailsEventArgs e)
        {
            RadComboBox countries = e.DetailsElement.FindName("rcbCountries") as RadComboBox;
            countries.ItemsSource = GetCountries();
        }
        // << radgridview-row-details-how-to-find-control-row-details-block_3-cs

        private IEnumerable GetCountries()
        {
            throw new NotImplementedException();
        }
    }
}