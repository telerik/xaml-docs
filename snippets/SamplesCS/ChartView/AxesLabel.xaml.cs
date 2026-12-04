using System;
using Telerik.Charting;
using System.Windows;
using Telerik.Windows.Controls;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class AxesLabel : Window
    {
        public AxesLabel()
        {
            this.InitializeComponent();
        }

        // >> radchartview-axes-label-defining_the_template_selector-xaml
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
        // << radchartview-axes-label-defining_the_template_selector-xaml
    }
}