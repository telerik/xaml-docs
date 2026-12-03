using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.TreeMap;
using System.Windows.Media;
using System.IO;

namespace WpfApplication.SamplesCS.TreeMap
{
    public partial class Mappings : Window
    {
        public Mappings()
        {
            this.InitializeComponent();
        }

        // >> radtreemap-mappings-block_1-cs
        public class FileCustomMapping : CustomMapping
        {
            protected override void Apply(RadTreeMapItem treemapItem, object dataItem)
            {
                if (dataItem is File)
                {
                    treemapItem.Background = new SolidColorBrush(Colors.Red);
                }
                else
                {
                    treemapItem.Background = new SolidColorBrush(Colors.Blue);
                }
            }

            protected override void Clear(RadTreeMapItem treemapItem, object dataItem)
            {
                treemapItem.ClearValue(RadTreeMapItem.BackgroundProperty);
            }
        }
        // << radtreemap-mappings-block_1-cs

    }
}