using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class HowtoHowToChangeThePositionOfTheTabStripOfRadtabcontrol : Window
    {
        public HowtoHowToChangeThePositionOfTheTabStripOfRadtabcontrol()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-howto-how-to-change-the-position-of-the-tab-strip-of-radtabcontrol-block_2-cs
        private void SetTabStripPlacement()
        {
            radTabControl.TabStripPlacement = System.Windows.Controls.Dock.Bottom;
        }
        // << radtabcontrol-howto-how-to-change-the-position-of-the-tab-strip-of-radtabcontrol-block_2-cs

    }
}