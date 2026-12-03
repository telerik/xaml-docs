using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadialMenu
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
            // >> radradialmenu-getting-started-block_3-cs
            var radialMenu = new RadRadialMenu();

            radialMenu.Items.Add(new RadRadialMenuItem() { Header = "Item 1" });
            radialMenu.Items.Add(new RadRadialMenuItem() { Header = "Item 2" });
            radialMenu.Items.Add(new RadRadialMenuItem() { Header = "Item 3" });
            // << radradialmenu-getting-started-block_3-cs
        }



    }
}