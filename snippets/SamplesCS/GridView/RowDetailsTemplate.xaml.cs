using Microsoft.Identity.Client;
using System.Windows;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.GridView.GettingStartedBuildingHierarchicalGridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class RowDetailsTemplate : Window
    {
        public RowDetailsTemplate()
        {
            this.InitializeComponent();
        }

        public class MainWindow
        {
            private RadGridView rowTemplateRadGridView;

            // >> radgridview-row-details-template-example_3_setting_the_itemssource_for_examples_1_and_2-cs
            public MainWindow()
            {
                InitializeComponent();

                this.rowTemplateRadGridView.ItemsSource = DivisionsService.GetDivisions();
            }
            // << radgridview-row-details-template-example_3_setting_the_itemssource_for_examples_1_and_2-cs

            public void InitializeComponent()
            {
            }
        }
    }
}