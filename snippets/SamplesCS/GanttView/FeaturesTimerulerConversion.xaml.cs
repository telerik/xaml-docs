using Telerik.Windows.Controls;
using System.Windows;
using System;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesTimerulerConversion : Window
    {
        private RadGanttView GanttView;

        public FeaturesTimerulerConversion()
        {
            this.InitializeComponent();
        }

        private void FirstMethod()
        {
            // >> radganttview-features-timeruler-conversion-block_1-cs
            double pixelsWidth = 760;
            var maxTicks = this.GanttView.VisibleRange.End.Subtract(this.GanttView.VisibleRange.Start).Ticks / pixelsWidth;
            this.GanttView.PixelLength = TimeSpan.FromTicks((long)maxTicks);
            // << radganttview-features-timeruler-conversion-block_1-cs
        }

        private void SecondMethod()
        {
            // >> radganttview-features-timeruler-conversion-block_2-cs
            var maxTicks = this.GanttView.PixelLength.Ticks;
            var pixels = this.GanttView.VisibleRange.End.Subtract(this.GanttView.VisibleRange.Start).Ticks / maxTicks;
            // << radganttview-features-timeruler-conversion-block_2-cs
        }
    }
}