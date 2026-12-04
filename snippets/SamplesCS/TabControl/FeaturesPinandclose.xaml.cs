using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.TabControl;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class FeaturesPinandclose : Window
    {
        RadTabItem myRadTabItem = new RadTabItem() { Header = "My Tab Item", Content = "My Tab Item Content" };
        public FeaturesPinandclose()
        {
            this.InitializeComponent();
            // >> radtabcontrol-features-pinandclose-block_4-cs
            TabItemCommands.TogglePin.Execute(null, myRadTabItem);
            // << radtabcontrol-features-pinandclose-block_4-cs

            // >> radtabcontrol-features-pinandclose-block_5-cs
            TabItemCommands.Close.Execute(null, myRadTabItem);
            // << radtabcontrol-features-pinandclose-block_5-cs
        }



    }
}