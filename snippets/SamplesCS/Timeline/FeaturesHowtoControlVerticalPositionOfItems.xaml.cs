using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class FeaturesHowtoControlVerticalPositionOfItems : Window
    {
        public FeaturesHowtoControlVerticalPositionOfItems()
        {
            this.InitializeComponent();
        }

    }
}
namespace WpfApplication.SamplesCS.Timeline
{
    using System;
    // >> radtimeline-features-howto-control-vertical-position-of-items-block_4-cs
    using System.Collections.Generic;
    using Telerik.Windows.Controls.Timeline;

    public class TimelineData
    {
        public DateTime Date { get; set; }
        public TimeSpan Time { get; set; }
        public int RowIndex { get; set; }
    }

    public class NewLineRowIndexGenerator : IItemRowIndexGenerator
    {
        public void GenerateRowIndexes(List<TimelineRowItem> dataItems)
        {
            foreach (TimelineRowItem item in dataItems)
            {
                item.RowIndex = (item.DataItem as TimelineData).RowIndex;
            }
        }
    }
    // << radtimeline-features-howto-control-vertical-position-of-items-block_4-cs
}