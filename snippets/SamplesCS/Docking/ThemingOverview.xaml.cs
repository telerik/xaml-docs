using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class ThemingOverview : UserControl
    {
        public ThemingOverview()
        {
            this.InitializeComponent();
        }
    }

    public class StylingPaneHeader : Window
    {
        private RadDocking radDocking = new RadDocking();

        private void InitializeComponent()
        {
        }

        // >> raddocking-theming-overview-block_1-cs
        public StylingPaneHeader()
        {
            InitializeComponent();
            StyleManager.SetTheme(this.radDocking, new Theme());
        }
        // << raddocking-theming-overview-block_1-cs
    }

    public class StylingPaneHeader1 : Window
    {
        private RadDocking radDocking = new RadDocking();

        private void InitializeComponent()
        {
        }

        // >> raddocking-theming-overview-block_3-cs
        public StylingPaneHeader1()
        {
            InitializeComponent();
            StyleManager.SetTheme(this.radDocking, new RadDockingTheme());
        }
        // << raddocking-theming-overview-block_3-cs
    }
}