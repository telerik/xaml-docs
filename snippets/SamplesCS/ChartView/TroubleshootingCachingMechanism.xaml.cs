using System;
using System.Windows;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class TroubleshootingCachingMechanism : Window
    {
        LinearAxis axis;
        public TroubleshootingCachingMechanism()
        {
            this.InitializeComponent();
            // >> radchartview-troubleshooting-caching-mechanism-example_1_updating_the_chart_s_api_by_resetting_the_labeltemplate-cs
            // change the size here

            var template = axis.LabelTemplate;
            axis.LabelTemplate = null;
            axis.LabelTemplate = template;
            // << radchartview-troubleshooting-caching-mechanism-example_1_updating_the_chart_s_api_by_resetting_the_labeltemplate-cs
        }


    }
}