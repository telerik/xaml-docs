using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.RadialMenu
{
    public partial class FeaturesContextmenu : Window
    {
        public FeaturesContextmenu()
        {
            this.InitializeComponent();
        }

        private TextBox textBox1 = new TextBox();

        private void ShowHideRadialContextMenu()
        {
            // >> radradialmenu-features-contextmenu-block_4-cs
            //show the RadialContextMenu
            RadialMenuCommands.Show.Execute(null, textBox1);

            //hide the RadialContextMenu
            RadialMenuCommands.Hide.Execute(null, textBox1);
            // << radradialmenu-features-contextmenu-block_4-cs
        }

    }
}