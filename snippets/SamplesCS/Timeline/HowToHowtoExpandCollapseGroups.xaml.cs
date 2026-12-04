using Telerik.Windows.Controls;
using System.Windows;
using System.Globalization;
using System.Windows.Data;
using System;
using Telerik.Windows.Controls.Timeline;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class HowToHowtoExpandCollapseGroups : Window
    {
        public HowToHowtoExpandCollapseGroups()
        {
            this.InitializeComponent();
        }

        // >> radtimeline-how-to-howto-expand-collapse-groups-block_3-cs
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null && value is string)
            {
                string groupKey = (string)value;
                string initiallyExpandedGroupKey = (string)parameter;

                if (groupKey == initiallyExpandedGroupKey)
                {
                    return true;
                }
            }

            return false;
        }
        // << radtimeline-how-to-howto-expand-collapse-groups-block_3-cs

        // >> radtimeline-how-to-howto-expand-collapse-groups-block_6-cs
        public static readonly DependencyProperty ExpandedGroupKeyProperty = DependencyProperty.RegisterAttached("ExpandedGroupKey",
            typeof(string), typeof(TimelineItemGroupControlBehavior), new PropertyMetadata(OnExpandedGroupKeyChanged));

        public static object GetExpandedGroupKey(DependencyObject obj)
        {
            return (string)obj.GetValue(ExpandedGroupKeyProperty);
        }

        public static void SetExpandedGroupKey(DependencyObject obj, string value)
        {
            obj.SetValue(ExpandedGroupKeyProperty, value);
        }

        private static void OnExpandedGroupKeyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            TimelineItemGroupControl timelineGroup = sender as TimelineItemGroupControl;
            if (timelineGroup == null || e.NewValue == null)
                return;

            timelineGroup.IsExpanded = string.Equals(timelineGroup.Header, (string)e.NewValue);
        }
        // << radtimeline-how-to-howto-expand-collapse-groups-block_6-cs

    }

    public class GroupKeyToIsExpandedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null && value is string)
            {
                string groupKey = (string)value;
                string initiallyExpandedGroupKey = (string)parameter;

                if (groupKey == initiallyExpandedGroupKey)
                {
                    return true;
                }
            }

            return false;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class TimelineItemGroupControlBehavior
    {
        public static readonly DependencyProperty ExpandedGroupKeyProperty = DependencyProperty.RegisterAttached("ExpandedGroupKey",
            typeof(string), typeof(TimelineItemGroupControlBehavior), new PropertyMetadata(OnExpandedGroupKeyChanged));

        public static object GetExpandedGroupKey(DependencyObject obj)
        {
            return (string)obj.GetValue(ExpandedGroupKeyProperty);
        }

        public static void SetExpandedGroupKey(DependencyObject obj, string value)
        {
            obj.SetValue(ExpandedGroupKeyProperty, value);
        }

        private static void OnExpandedGroupKeyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            TimelineItemGroupControl timelineGroup = sender as TimelineItemGroupControl;
            if (timelineGroup == null || e.NewValue == null)
                return;

            timelineGroup.IsExpanded = string.Equals(timelineGroup.Header, (string)e.NewValue);
        }
    }
}