using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Telerik.Charting;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class Export : Window
    {
        public Export()
        {
            this.InitializeComponent();
            // >> radchartview-export-block_2-cs
            string filename = "ExportedChart.png";
            using (Stream fileStream = File.Open(filename, FileMode.OpenOrCreate))
            {
                Telerik.Windows.Media.Imaging.ExportExtensions.ExportToImage(this.chart, fileStream, new PngBitmapEncoder());
            }
            // << radchartview-export-block_2-cs
        }


    }
}