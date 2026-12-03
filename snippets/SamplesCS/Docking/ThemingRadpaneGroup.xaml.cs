using Telerik.Windows.Controls;
using WpfApplication.SamplesCS.Docking;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class ThemingRadpaneGroup : Window
    {
        public ThemingRadpaneGroup()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.Docking.ThemingRadpaneGroupExample
{
    public class App
    {
        private RadDocking radDocking = new RadDocking();

        private void InitializeComponent()
        {
        }

        // >> raddocking-theming-radpane-group-block_4-cs
        public App()
        {
            InitializeComponent();
            StyleManager.SetTheme(this.radDocking, new RadDockingTheme());
        }
        // << raddocking-theming-radpane-group-block_4-cs
    }
}