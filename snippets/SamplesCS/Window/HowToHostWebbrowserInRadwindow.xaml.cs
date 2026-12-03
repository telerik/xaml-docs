using Telerik.Windows.Controls;
using System;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls.Navigation;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class HowToHostWebbrowserInRadwindow : Window
    {
        public HowToHostWebbrowserInRadwindow()
        {
            this.InitializeComponent();
        }

        private void ShowWebBrowserWindow()
        {
            // >> radwindow-how-to-host-webbrowser-in-radwindow-block_1-cs
            var window = new RadWindow
            {
                Content = new WebBrowser { Source = new Uri("http://www.telerik.com/") },
                Width = 700,
                Height = 500
            };
            RadWindowInteropHelper.SetAllowTransparency(window, false);
            window.Show();
            // << radwindow-how-to-host-webbrowser-in-radwindow-block_1-cs
        }

    }
}