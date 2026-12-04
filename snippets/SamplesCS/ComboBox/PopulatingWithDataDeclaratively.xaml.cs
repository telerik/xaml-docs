using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class PopulatingWithDataDeclaratively : Window
    {
        Grid hostPanel;
        public PopulatingWithDataDeclaratively()
        {
            this.InitializeComponent();
            // >> radcombobox-populating-with-data-declaratively-block_2-cs
            var comboBox = new RadComboBox();
            comboBox.Items.Add(new RadComboBoxItem() { Content = "Alapattah" });
            comboBox.Items.Add(new RadComboBoxItem() { Content = "Homestead" });
            comboBox.Items.Add(new RadComboBoxItem() { Content = "Medley" });
            comboBox.Items.Add(new RadComboBoxItem() { Content = "Kendall" });
            comboBox.Items.Add(new RadComboBoxItem() { Content = "Pinecrest" });

            this.hostPanel.Children.Add(comboBox);
            // << radcombobox-populating-with-data-declaratively-block_2-cs
        }


    }
}