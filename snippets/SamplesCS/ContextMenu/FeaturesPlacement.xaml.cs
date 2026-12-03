using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ContextMenu
{
    public partial class FeaturesPlacement : Window
    {
        public FeaturesPlacement()
        {
            this.InitializeComponent();
        }

        public class Default_Cs
        {
            private void InitializeComponent() { }
            private RadContextMenu radContextMenu = new RadContextMenu();
            private TextBox InputBox = new TextBox();

            // >> radcontextmenu-features-placement-block_3-cs
            public Default_Cs()
            {
                InitializeComponent();
                this.radContextMenu.PlacementTarget = this.InputBox;
                this.radContextMenu.IsOpen = true;
            }
            // << radcontextmenu-features-placement-block_3-cs
        }
    }
}