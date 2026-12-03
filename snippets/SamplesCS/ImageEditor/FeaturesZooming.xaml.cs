using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.ImageEditor
{
    public partial class FeaturesZooming : Window
    {
        public FeaturesZooming()
        {
            this.InitializeComponent();
        }

        // >> radimageeditor-features-zooming-example_4_defining_scalefactorchanged_event_handler-cs
        private void RadImageEditor_ScaleFactorChanged(object sender, EventArgs e)
        {
        }
        // << radimageeditor-features-zooming-example_4_defining_scalefactorchanged_event_handler-cs
    }
}