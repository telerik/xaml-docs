using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class FeaturesPopulatingWithDataSelectionbox : Window
    {
        public FeaturesPopulatingWithDataSelectionbox()
        {
            this.InitializeComponent();
        }

        // >> radcombobox-features-populating-with-data-selectionbox-example_1_setting_up_the_model-cs
        public class DataItem
        {
            public string Name { get; set; }
        }
        // << radcombobox-features-populating-with-data-selectionbox-example_1_setting_up_the_model-cs

        private class MainWindow : Window
        {
            private void InitializeComponent()
            {
            }

            // >> radcombobox-features-populating-with-data-selectionbox-example_2_setting_up_the_data-cs
            public MainWindow()
            {
                InitializeComponent();

                var source = new ObservableCollection<DataItem>()
            {
                new DataItem() { Name = "Item 1" },
                new DataItem() { Name = "Item 2" },
                new DataItem() { Name = "Item 3" },
            };
                this.DataContext = source;
            }
            // << radcombobox-features-populating-with-data-selectionbox-example_2_setting_up_the_data-cs
        }
    }
}