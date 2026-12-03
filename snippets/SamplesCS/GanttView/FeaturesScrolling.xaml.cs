using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls.GanttView.Scrolling;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesScrolling : Window
    {
        private RadGanttView GanttView;
        private GanttTask task4;

        public FeaturesScrolling()
        {
            this.InitializeComponent();
        }

        private void ScrollingExamples()
        {
            // >> radganttview-features-scrolling-example_1_calling_the_scrollintoview_method-cs
            GanttView.ScrollingService.ScrollIntoView(task4);
            // << radganttview-features-scrolling-example_1_calling_the_scrollintoview_method-cs

            // >> radganttview-features-scrolling-example_2_calling_scrollintoview_method_with_scrollsettings-cs
            var settings = new ScrollSettings() { HorizontalScrollPosition = HorizontalScrollPosition.Right, VerticalScrollPosition = VerticalScrollPosition.Anywhere };
            GanttView.ScrollingService.ScrollIntoView(task4, settings);
            // << radganttview-features-scrolling-example_2_calling_scrollintoview_method_with_scrollsettings-cs

            // >> radganttview-features-scrolling-example_3_calling_scrolltodatetime_method-cs
            GanttView.ScrollingService.ScrollToDateTime(DateTime.Today.AddDays(3));
            // << radganttview-features-scrolling-example_3_calling_scrolltodatetime_method-cs

            // >> radganttview-features-scrolling-example_4_calling_scrolltocolumn_method-cs
            GanttView.ScrollingService.ScrollToColumn(2);
            // << radganttview-features-scrolling-example_4_calling_scrolltocolumn_method-cs

            // >> radganttview-features-scrolling-example_5_calling_scrolltorow_method-cs
            GanttView.ScrollingService.ScrollToRow(2);
            // << radganttview-features-scrolling-example_5_calling_scrolltorow_method-cs

            // >> radganttview-features-scrolling-example_6_calling_scrollhorizontalto_method-cs
            GanttView.ScrollingService.ScrollHorizontalTo(100, GanttScrollArea.TimeLineArea);
            // << radganttview-features-scrolling-example_6_calling_scrollhorizontalto_method-cs

            // >> radganttview-features-scrolling-example_7_calling_scrollverticalto_method-cs
            GanttView.ScrollingService.ScrollVerticalTo(50);
            // << radganttview-features-scrolling-example_7_calling_scrollverticalto_method-cs

            // >> radganttview-features-scrolling-example_8_setting_scrollsettings-cs
            GanttView.ScrollingService.ScrollSettings.HorizontalScrollPosition = HorizontalScrollPosition.Right;
            GanttView.ScrollingService.ScrollSettings.VerticalScrollPosition = VerticalScrollPosition.Anywhere;
            // << radganttview-features-scrolling-example_8_setting_scrollsettings-cs

            // >> radganttview-features-scrolling-example_9_disable_auto_scrolling-cs
            GanttView.ScrollingService.ScrollSettings.HorizontalScrollPosition = HorizontalScrollPosition.None;
            GanttView.ScrollingService.ScrollSettings.VerticalScrollPosition = VerticalScrollPosition.None;
            // << radganttview-features-scrolling-example_9_disable_auto_scrolling-cs
        }
    }
}