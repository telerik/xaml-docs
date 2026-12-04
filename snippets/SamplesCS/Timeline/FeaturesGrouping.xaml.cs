using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Data;
using System.Globalization;
using System;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class FeaturesGrouping : Window
    {
        public FeaturesGrouping()
        {
            this.InitializeComponent();
        }

    }
}
namespace WpfApplication.SamplesCS.Timeline
{
    // >> radtimeline-features-grouping-block_1-cs
    public class RadTimelineDataItem
    {
        public DateTime StartDate { get; set; }

        public TimeSpan Duration { get; set; }

        public string GroupName { get; set; }
    }

    public class RadTimelineGroupingViewModel
    {
        public RadTimelineGroupingViewModel()
        {
            this.PeriodStart = DateTime.Today;
            this.PeriodEnd = DateTime.Today.AddYears(1);
            this.VisiblePeriodStart = DateTime.Today;
            this.VisiblePeriodEnd = DateTime.Today.AddMonths(1);

            this.GenerateTimelineData();
        }

        public DateTime PeriodStart { get; set; }

        public DateTime PeriodEnd { get; set; }

        public DateTime VisiblePeriodStart { get; set; }

        public DateTime VisiblePeriodEnd { get; set; }

        public ObservableCollection<RadTimelineDataItem> TimelineItems { get; set; }

        private void GenerateTimelineData()
        {
            Random random = new Random();
            ObservableCollection<RadTimelineDataItem> items = new ObservableCollection<RadTimelineDataItem>();

            for (DateTime date = this.PeriodStart; date < this.PeriodEnd; date = date.AddDays(2))
            {
                items.Add(new RadTimelineDataItem() { StartDate = date, Duration = TimeSpan.FromDays(random.Next(0, 10)), GroupName = string.Format("Group{0}", random.Next(1, 4)) });
            }

            this.TimelineItems = items;
        }
    }
    // << radtimeline-features-grouping-block_1-cs
}
namespace WpfApplication.SamplesCS.Timeline
{
    public partial class FeaturesGrouping
    {
        // >> radtimeline-features-grouping-block_8-cs
        public class GroupKeyToIsExpandedConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                string groupKey = value as string;

                if (groupKey != null && groupKey == "Group1")
                    return true;

                return false;
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }
        // << radtimeline-features-grouping-block_8-cs

    }
}