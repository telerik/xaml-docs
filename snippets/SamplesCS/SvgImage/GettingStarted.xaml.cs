using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.SvgImage
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
            // >> radsvgimage-getting-started-block_4-cs
            this.svgImage.XmlSource = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"no\"?>\r\n<svg height=\"100\" width=\"100\">\r\n  <circle cx=\"50\" cy=\"50\" r=\"40\" stroke=\"black\" stroke-width=\"3\" fill=\"red\" />\r\n</svg>";
            // << radsvgimage-getting-started-block_4-cs
        }



    }
}