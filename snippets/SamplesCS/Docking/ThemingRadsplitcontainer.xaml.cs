using Telerik.Windows.Controls;
using WpfApplication.SamplesCS.Docking;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class ThemingRadsplitcontainer : Window
    {
        public ThemingRadsplitcontainer()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.Docking.ThemingRadsplitcontainerExample
{
    public class App
    {
        private RadDocking radDocking = new RadDocking();

        private void InitializeComponent()
        {
        }

        // >> raddocking-theming-radsplitcontainer-block_4-cs
        public App()
        {
            InitializeComponent();
            StyleManager.SetTheme(this.radDocking, new RadDockingTheme());
        }
        // << raddocking-theming-radsplitcontainer-block_4-cs
    }
}