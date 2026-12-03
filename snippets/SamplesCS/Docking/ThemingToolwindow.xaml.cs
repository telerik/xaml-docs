using Telerik.Windows.Controls;
using WpfApplication.SamplesCS.Docking;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class ThemingToolwindow : Window
    {
        public ThemingToolwindow()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.Docking.ThemingToolwindowExample
{
    public class App
    {
        private RadDocking radDocking = new RadDocking();

        private void InitializeComponent()
        {
        }

        // >> raddocking-theming-toolwindow-block_4-cs
        public App()
        {
            InitializeComponent();
            StyleManager.SetTheme(this.radDocking, new RadDockingTheme());
        }
        // << raddocking-theming-toolwindow-block_4-cs
    }
}