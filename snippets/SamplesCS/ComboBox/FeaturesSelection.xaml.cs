using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radcombobox-features-selection-block_1-cs
            RadComboBoxItem selectedItem = radComboBox.SelectedItem as RadComboBoxItem;
            // << radcombobox-features-selection-block_1-cs
        }

        private void Block2Method()
        {
            // >> radcombobox-features-selection-block_2-cs
            Agency agency = radComboBox.SelectedItem as Agency;
            // << radcombobox-features-selection-block_2-cs
        }

        // >> radcombobox-features-selection-block_3-cs
        public class Agency
        {
            public string Name
            {
                get;
                set;
            }
            public string Phone
            {
                get;
                set;
            }
        }
        // << radcombobox-features-selection-block_3-cs

        private void Block6Method()
        {
            // >> radcombobox-features-selection-block_6-cs
            string text = radComboBox.Text;
            // << radcombobox-features-selection-block_6-cs
        }
    }
}