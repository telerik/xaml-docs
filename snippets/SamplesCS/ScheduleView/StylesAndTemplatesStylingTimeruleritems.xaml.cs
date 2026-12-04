using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class StylesAndTemplatesStylingTimeruleritems : Window
    {
        public StylesAndTemplatesStylingTimeruleritems()
        {
            this.InitializeComponent();
        }


    }

    // >> radscheduleview-styles-and-templates-styling-timeruleritems-block_5-cs
    public class CustomTimeRulerItemStyleSelector : OrientedTimeRulerItemStyleSelector
    {
        public Style MinorTickLineStyle { get; set; }
        public Style MajorTickLineStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container, ViewDefinitionBase activeViewDeifinition)
        {
            if (container is TimeRulerLine)
            {
                TickData tick = item as TickData;
                if (tick.Type == TickType.Major)
                {
                    return MajorTickLineStyle;
                }
                return MinorTickLineStyle;
            }
            return base.SelectStyle(item, container, activeViewDeifinition);
        }
    }
    // << radscheduleview-styles-and-templates-styling-timeruleritems-block_5-cs
}