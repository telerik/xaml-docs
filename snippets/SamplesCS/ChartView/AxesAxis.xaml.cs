using System;
using Telerik.Charting;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class AxesAxis : Window
    {
        public AxesAxis()
        {
            this.InitializeComponent();
        }


    }

    // >> radchartview-axes-axis-binarytemplateselector_definition-cs
    public class BinaryTemplateSelector : DataTemplateSelector
    {
        public DataTemplate Template1
        {
            get;
            set;
        }
        public DataTemplate Template2
        {
            get;
            set;
        }
        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            DataTemplate tmp = this.Template1;
            this.Template1 = this.Template2;
            this.Template2 = tmp;
            return tmp;
        }
    }
    // << radchartview-axes-axis-binarytemplateselector_definition-cs
}