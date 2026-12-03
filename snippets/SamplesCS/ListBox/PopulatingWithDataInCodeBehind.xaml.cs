using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ListBox
{
    public partial class PopulatingWithDataInCodeBehind : Window
    {
        public PopulatingWithDataInCodeBehind()
        {
            this.InitializeComponent();
            // >> radlistbox-populating-with-data-in-code-behind-block_2-cs


            var item1 = new RadListBoxItem() { Content = "Australia" };
            radListBox.Items.Add(item1);
            var item2 = new RadListBoxItem() { Content = "Brazil" };
            radListBox.Items.Add(item2);

            // << radlistbox-populating-with-data-in-code-behind-block_2-cs
        }



        // >> radlistbox-populating-with-data-in-code-behind-block_3-cs
        private void RemoveFirstItem()
        {
            this.radListBox.Items.Remove(this.radListBox.Items[0]);
        }
        // << radlistbox-populating-with-data-in-code-behind-block_3-cs

    }
}