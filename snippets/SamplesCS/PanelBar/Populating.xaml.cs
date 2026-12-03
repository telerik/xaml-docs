using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PanelBar
{
    public partial class Populating : Window
    {
        public Populating()
        {
            this.InitializeComponent();
            // >> radpanelbar-populating-block_2-cs
            RadPanelBar myPanelBar = new RadPanelBar();
            RadPanelBarItem item1 = new RadPanelBarItem() { Header = "Item 1" };
            RadPanelBarItem item2 = new RadPanelBarItem() { Header = "Item 2" };
            RadPanelBarItem item3 = new RadPanelBarItem() { Header = "Item 3" };
            myPanelBar.Items.Add(item1);
            myPanelBar.Items.Add(item2);
            myPanelBar.Items.Add(item3);
            // << radpanelbar-populating-block_2-cs
        }



    }
}