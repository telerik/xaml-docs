using System.Text.RegularExpressions;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Virtualkeyboard
{
    public partial class CultureSupport : System.Windows.Window
    {
        RadVirtualKeyboard virtualKeyboard;
        public CultureSupport()
        {
            this.InitializeComponent();
            // >> radvirtualkeyboard-culture-support-block_2-xaml
            virtualKeyboard.Culture = new System.Globalization.CultureInfo("bg-BG");
            // << radvirtualkeyboard-culture-support-block_2-xaml
        }

    }
}