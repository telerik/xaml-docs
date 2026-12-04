using Telerik.Windows.Controls;
using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.Navigation;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class FeaturesRadwindowinterophelper : Window
    {
        public FeaturesRadwindowinterophelper()
        {
            this.InitializeComponent();
        }

        private void ConfigureInterop()
        {
            // >> radwindow-features-radwindowinterophelper-block_2-cs
            RadWindowInteropHelper.SetClipMaskCornerRadius(this, new CornerRadius(0));
            RadWindowInteropHelper.SetAllowTransparency(this, false);
            RadWindowInteropHelper.SetOpaqueWindowBackground(this, Brushes.Red);
            RadWindowInteropHelper.SetTitle(this, "Custom Window");
            RadWindowInteropHelper.SetIcon(this, new BitmapImage(new Uri("../../icon.png", UriKind.RelativeOrAbsolute)));
            RadWindowInteropHelper.SetShowInTaskbar(this, true);
            // << radwindow-features-radwindowinterophelper-block_2-cs
        }

    }
}