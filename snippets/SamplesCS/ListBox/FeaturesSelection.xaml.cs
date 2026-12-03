using Telerik.Windows.Controls;
using System.Windows;
using System.Collections;

namespace WpfApplication.SamplesCS.ListBox
{
    public partial class FeaturesSelection : Window
    {

        public FeaturesSelection()
        {
            this.InitializeComponent();
            // >> radlistbox-features-selection-block_1-cs
            var selectedItem = radListBox.SelectedItem as RadListBoxItem;
            // << radlistbox-features-selection-block_1-cs

            // >> radlistbox-features-selection-block_2-cs
            var customer = radListBox.SelectedItem as Customer;
            // << radlistbox-features-selection-block_2-cs
            // >> radlistbox-features-selection-block_6-cs
            IList selection = this.radListBox.SelectedItems;
            // << radlistbox-features-selection-block_6-cs
        }



        // >> radlistbox-features-selection-block_3-cs
        public class Customer
        {
            public string Name { get; set; }
            public string City { get; set; }
        }
        // << radlistbox-features-selection-block_3-cs



    }
}