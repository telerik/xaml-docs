using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class RowDetailsExternalRowDetails : Window
    {
        public RowDetailsExternalRowDetails()
        {
            this.InitializeComponent();
            // >> radgridview-row-details-external-row-details-example_2_setting_the_detailsprovider-cs
            this.ExternalPresenter.DetailsProvider = this.radGridView.RowDetailsProvider;
            // << radgridview-row-details-external-row-details-example_2_setting_the_detailsprovider-cs
        }
    }
}