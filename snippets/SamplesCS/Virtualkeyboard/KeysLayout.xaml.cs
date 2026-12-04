using Telerik.Windows.Controls;
using System;
using System.Windows;
using System.Windows.Resources;

namespace WpfApplication.SamplesCS.Virtualkeyboard
{
    public partial class KeysLayout : System.Windows.Window
    {
        public KeysLayout()
        {
            this.InitializeComponent();
        }

        private RadVirtualKeyboard virtualKeyboard = new RadVirtualKeyboard();
        private string xmlString = string.Empty;

        void LoadLayoutFromString()
        {
            // >> radvirtualkeyboard-keys-layout-block_2-cs
            virtualKeyboard.LoadLayout(xmlString);
            // << radvirtualkeyboard-keys-layout-block_2-cs
        }

        void LoadLayoutFromResource()
        {
            // >> radvirtualkeyboard-keys-layout-block_3-cs
            StreamResourceInfo info = Application.GetResourceStream(new Uri(@"/WpfApplication;component/keys-layout-file.xml", UriKind.Relative));
            virtualKeyboard.LoadLayout(info.Stream);
            // << radvirtualkeyboard-keys-layout-block_3-cs
        }

        void LoadLayoutFromFile()
        {
            // >> radvirtualkeyboard-keys-layout-block_4-cs
            virtualKeyboard.LoadLayout(filename: null);
            // << radvirtualkeyboard-keys-layout-block_4-cs
        }

    }
}