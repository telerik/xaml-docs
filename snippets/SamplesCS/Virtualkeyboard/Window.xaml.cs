using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Virtualkeyboard
{
    public partial class Window : System.Windows.Window
    {
        public Window()
        {
            this.InitializeComponent();
        }

        void ShowKeyboardWindow()
        {
            // >> radvirtualkeyboard-window-block_1-cs
            var keyboardWindow = new RadVirtualKeyboardWindow(new RadVirtualKeyboard());
            keyboardWindow.Show();
            // << radvirtualkeyboard-window-block_1-cs
        }

    }
}