using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.OutlookBar
{
    public partial class FeaturesResizing : Window
    {
        public FeaturesResizing()
        {
            this.InitializeComponent();
        }
        // >> radoutlookbar-features-resizing-block_7-xaml
        private void RadOutlookBar_ItemPositionChanged(object sender, PositionChangedEventArgs e)
        {
            var outlookBarItem = (RadOutlookBarItem)e.OriginalSource;
            OutlookBarItemPosition oldPosition = e.OldPosition;
            OutlookBarItemPosition newPosition = e.NewPosition;
        }
        //<< radoutlookbar-features-resizing-block_7-xaml

    }
}