using Telerik.Windows.Controls;
using WpfApplication.SamplesCS.Docking;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class ThemingPaneHeader : Window
    {
        public ThemingPaneHeader()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.Docking.ThemingPaneHeaderExample
{
    public class App
    {
        private RadDocking radDocking = new RadDocking();

        private void InitializeComponent()
        {
        }

        // >> raddocking-theming-pane-header-block_4-cs
        public App()
        {
            InitializeComponent();
            StyleManager.SetTheme(this.radDocking, new RadDockingTheme());
        }
        // << raddocking-theming-pane-header-block_4-cs
    }
}