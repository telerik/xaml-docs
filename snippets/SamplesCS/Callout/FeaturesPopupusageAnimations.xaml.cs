using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Callout
{
    public partial class FeaturesPopupusageAnimations : Window
    {
        public FeaturesPopupusageAnimations()
        {
            this.InitializeComponent();

            // >> radcallout-features-popupusage-animations-example_11_disable_animation-cs
            CalloutPopupService.IsAnimationEnabled = false;
            // << radcallout-features-popupusage-animations-example_11_disable_animation-cs
        }

        // >> radcallout-features-popupusage-animations-example_2_setting_radcallout_in_code_behind-cs
        private void RadButton_Click(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout" };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                ShowAnimationType = CalloutAnimation.Move,
                CloseAnimationType = CalloutAnimation.Scale,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-features-popupusage-animations-example_2_setting_radcallout_in_code_behind-cs

        // >> radcallout-features-popupusage-animations-example_3_show_and_close_animation_with_easing_functions_applied-cs
        private void RadButton_Click1(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout" };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                ShowAnimationDuration = 0.55d,
                ShowAnimationEasing = new BounceEase() { EasingMode = EasingMode.EaseOut, Bounces = 20, Bounciness = 5 },
                CloseAnimationEasing = new CircleEase() { EasingMode = EasingMode.EaseOut, },
                CloseAnimationDuration = 0.3d,
                ShowAnimationType = CalloutAnimation.Move,
                CloseAnimationType = CalloutAnimation.Scale,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-features-popupusage-animations-example_3_show_and_close_animation_with_easing_functions_applied-cs

        // >> radcallout-features-popupusage-animations-example_4_setting_fade_animation-cs
        private void RadButton_Click2(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout", CalloutType = CalloutType.Cloud };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                ShowAnimationDuration = 0.55d,
                ShowAnimationEasing = new BounceEase() { EasingMode = EasingMode.EaseOut, Bounces = 20, Bounciness = 5 },
                CloseAnimationEasing = new CircleEase() { EasingMode = EasingMode.EaseOut, },
                CloseAnimationDuration = 0.3d,
                ShowAnimationType = CalloutAnimation.Fade,
                CloseAnimationType = CalloutAnimation.Fade,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-features-popupusage-animations-example_4_setting_fade_animation-cs

        // >> radcallout-features-popupusage-animations-example_5_setting_move_animation-cs
        private void RadButton_Click3(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout", CalloutType = CalloutType.Ellipse };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                ShowAnimationDuration = 0.55d,
                ShowAnimationEasing = new BounceEase() { EasingMode = EasingMode.EaseOut, Bounces = 20, Bounciness = 5 },
                CloseAnimationEasing = new CircleEase() { EasingMode = EasingMode.EaseOut, },
                CloseAnimationDuration = 0.3d,
                ShowAnimationType = CalloutAnimation.Move,
                CloseAnimationType = CalloutAnimation.Move,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-features-popupusage-animations-example_5_setting_move_animation-cs

        // >> radcallout-features-popupusage-animations-example_6_setting_fadeandmove_animation-cs
        private void RadButton_Click4(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout", CalloutType = CalloutType.Kaboom };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                ShowAnimationDuration = 0.55d,
                ShowAnimationEasing = new BounceEase() { EasingMode = EasingMode.EaseOut, Bounces = 20, Bounciness = 5 },
                CloseAnimationEasing = new CircleEase() { EasingMode = EasingMode.EaseOut, },
                CloseAnimationDuration = 0.3d,
                ShowAnimationType = CalloutAnimation.FadeAndMove,
                CloseAnimationType = CalloutAnimation.FadeAndMove,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-features-popupusage-animations-example_6_setting_fadeandmove_animation-cs

        // >> radcallout-features-popupusage-animations-example_7_setting_reveal_animation-cs
        private void RadButton_Click5(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout", CalloutType = CalloutType.Rectangle };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                ShowAnimationDuration = 0.55d,
                ShowAnimationEasing = new BounceEase() { EasingMode = EasingMode.EaseOut, Bounces = 20, Bounciness = 5 },
                CloseAnimationEasing = new CircleEase() { EasingMode = EasingMode.EaseOut, },
                CloseAnimationDuration = 0.3d,
                ShowAnimationType = CalloutAnimation.Reveal,
                CloseAnimationType = CalloutAnimation.Reveal,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-features-popupusage-animations-example_7_setting_reveal_animation-cs

        // >> radcallout-features-popupusage-animations-example_8_setting_fadeandreveal_animation-cs
        private void RadButton_Click6(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout", CalloutType = CalloutType.RoundedRectangle };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                ShowAnimationDuration = 0.55d,
                ShowAnimationEasing = new BounceEase() { EasingMode = EasingMode.EaseOut, Bounces = 20, Bounciness = 5 },
                CloseAnimationEasing = new CircleEase() { EasingMode = EasingMode.EaseOut, },
                CloseAnimationDuration = 0.3d,
                ShowAnimationType = CalloutAnimation.FadeAndReveal,
                CloseAnimationType = CalloutAnimation.FadeAndReveal,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-features-popupusage-animations-example_8_setting_fadeandreveal_animation-cs

        // >> radcallout-features-popupusage-animations-example_9_setting_scale_animation-cs
        private void RadButton_Click7(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout", CalloutType = CalloutType.Cloud };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                ShowAnimationDuration = 0.55d,
                ShowAnimationEasing = new BounceEase() { EasingMode = EasingMode.EaseOut, Bounces = 20, Bounciness = 5 },
                CloseAnimationEasing = new CircleEase() { EasingMode = EasingMode.EaseOut, },
                CloseAnimationDuration = 0.3d,
                ShowAnimationType = CalloutAnimation.Scale,
                CloseAnimationType = CalloutAnimation.Scale,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-features-popupusage-animations-example_9_setting_scale_animation-cs

        // >> radcallout-features-popupusage-animations-example_10_setting_fadeandscale_animation-cs
        private void RadButton_Click8(object sender, RoutedEventArgs e)
        {
            RadCallout callout = new RadCallout() { Background = Brushes.DeepSkyBlue, Content = "My Callout", CalloutType = CalloutType.Ellipse };

            CalloutPopupSettings settings = new CalloutPopupSettings()
            {
                Placement = System.Windows.Controls.Primitives.PlacementMode.Top,
                ShowAnimationDuration = 0.55d,
                ShowAnimationEasing = new BounceEase() { EasingMode = EasingMode.EaseOut, Bounces = 20, Bounciness = 5 },
                CloseAnimationEasing = new CircleEase() { EasingMode = EasingMode.EaseOut, },
                CloseAnimationDuration = 0.3d,
                ShowAnimationType = CalloutAnimation.FadeAndScale,
                CloseAnimationType = CalloutAnimation.FadeAndScale,
            };

            CalloutPopupService.Show(callout, sender as FrameworkElement, settings);
        }
        // << radcallout-features-popupusage-animations-example_10_setting_fadeandscale_animation-cs


    }
}