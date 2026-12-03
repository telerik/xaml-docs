using System;
using Telerik.Charting;
using System.Windows;
using Telerik.Windows.Controls;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesConversion : Window
    {
        public FeaturesConversion()
        {
            this.InitializeComponent();
        }
        RadCartesianChart radCartesianChart1;

        // >> radchartview-features-conversion-block_1-cs
        private void UIElement_MouseMove(object sender, MouseEventArgs e)
        {
            Point mousePosition = e.GetPosition(radCartesianChart1);
            DataTuple tuple = radCartesianChart1.ConvertPointToData(mousePosition);

            string Category = (string)tuple.FirstValue;
            double Value = (double)tuple.SecondValue;
            //...
        }
        // << radchartview-features-conversion-block_1-cs
    }
}