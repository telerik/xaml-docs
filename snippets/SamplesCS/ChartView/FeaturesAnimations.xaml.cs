using System;
using Telerik.Charting;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using Telerik.Windows.Controls.Animation;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesAnimations : Window
    {
        public FeaturesAnimations()
        {
            this.InitializeComponent();
        }
    }

    // >> radchartview-features-animations-example_8_custom_point_animation-cs
    public class CustomAnimation : ChartAnimationBase
    {
        protected override RadAnimation BuildPointAnimation(FrameworkElement visual, DataPoint point, RadRect plotAreaClip)
        {
            AnimationGroup g = new AnimationGroup();
            g.Children.Add(new FadeAnimation());
            MoveAnimation moveAnimation = new MoveAnimation()
            {
                Duration = this.Duration,
                Easing = this.Easing,
            };
            double width = plotAreaClip.Right - point.LayoutSlot.X;
            double height = plotAreaClip.Bottom - point.LayoutSlot.Y;
            MoveAnimation.SetOldPosition(visual, new Point(width, height));
            MoveAnimation.SetCurrentPosition(visual, new Point(0, 0));
            g.Children.Add(moveAnimation);
            return g;
        }
    }
    // << radchartview-features-animations-example_8_custom_point_animation-cs
}