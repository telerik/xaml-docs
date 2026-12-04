using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class StylesAndTemplatesStylingGroupheaders : Window
    {
        public StylesAndTemplatesStylingGroupheaders()
        {
            this.InitializeComponent();
        }
    }
    // >> radscheduleview-styles-and-templates-styling-groupheaders-block_5-cs
    public class CustomGroupHeaderStyleSelector : OrientedGroupHeaderStyleSelector
    {
        public Style CalendarStyle { get; set; }

        public Style DateStyle { get; set; }

        public override Style SelectStyle(object item, DependencyObject container, ViewDefinitionBase activeViewDeifinition)
        {
            var groupHeader = container as GroupHeader;
            if (groupHeader != null)
            {
                var groupKey = groupHeader.GroupKey as Resource;
                if (groupKey != null && groupKey.ResourceType == "Calendar")
                {
                    return this.CalendarStyle;
                }
                else if (groupHeader.GroupKey is DateTime)
                {
                    return this.DateStyle;
                }
            }

            return base.SelectStyle(item, container, activeViewDeifinition);
        }
    }
    // << radscheduleview-styles-and-templates-styling-groupheaders-block_5-cs
}