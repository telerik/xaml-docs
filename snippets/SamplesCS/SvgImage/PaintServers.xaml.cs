using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.SvgImage
{
    public partial class PaintServers : Window
    {
        public PaintServers()
        {
            this.InitializeComponent();
        }
    }
    // >> radsvgimage-paint-servers-block_1-cs
    public class CustomDictionary : Dictionary<string, Brush> { }
    // << radsvgimage-paint-servers-block_1-cs
}