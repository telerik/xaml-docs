Imports System.Windows
Imports System.Windows.Media
Imports System.Windows.Media.Animation
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.Callout
    Public Partial Class FeaturesPopupusageAnimations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radcallout-features-popupusage-animations-example_11_disable_animation-vb
            CalloutPopupService.IsAnimationEnabled = False
            ' << radcallout-features-popupusage-animations-example_11_disable_animation-vb
        End Sub

        ' >> radcallout-features-popupusage-animations-example_2_setting_radcallout_in_code_behind-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout"
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top,
    .ShowAnimationType = CalloutAnimation.Move,
    .CloseAnimationType = CalloutAnimation.Scale
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-features-popupusage-animations-example_2_setting_radcallout_in_code_behind-vb

        ' >> radcallout-features-popupusage-animations-example_3_show_and_close_animation_with_easing_functions_applied-vb
        Private Sub RadButton_Click1(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout"
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top,
    .ShowAnimationDuration = 0.55R,
    .ShowAnimationEasing = New BounceEase() With {
        .EasingMode = EasingMode.EaseOut,
        .Bounces = 20,
        .Bounciness = 5
    },
    .CloseAnimationEasing = New CircleEase() With {
        .EasingMode = EasingMode.EaseOut
    },
    .CloseAnimationDuration = 0.3R,
    .ShowAnimationType = CalloutAnimation.Move,
    .CloseAnimationType = CalloutAnimation.Scale
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-features-popupusage-animations-example_3_show_and_close_animation_with_easing_functions_applied-vb

        ' >> radcallout-features-popupusage-animations-example_4_setting_fade_animation-vb
        Private Sub RadButton_Click2(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout",
                .CalloutType = CalloutType.Cloud
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top,
    .ShowAnimationDuration = 0.55R,
    .ShowAnimationEasing = New BounceEase() With {
        .EasingMode = EasingMode.EaseOut,
        .Bounces = 20,
        .Bounciness = 5
    },
    .CloseAnimationEasing = New CircleEase() With {
        .EasingMode = EasingMode.EaseOut
    },
    .CloseAnimationDuration = 0.3R,
    .ShowAnimationType = CalloutAnimation.Fade,
    .CloseAnimationType = CalloutAnimation.Fade
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-features-popupusage-animations-example_4_setting_fade_animation-vb

        ' >> radcallout-features-popupusage-animations-example_5_setting_move_animation-vb
        Private Sub RadButton_Click3(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout",
                .CalloutType = CalloutType.Ellipse
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top,
    .ShowAnimationDuration = 0.55R,
    .ShowAnimationEasing = New BounceEase() With {
        .EasingMode = EasingMode.EaseOut,
        .Bounces = 20,
        .Bounciness = 5
    },
    .CloseAnimationEasing = New CircleEase() With {
        .EasingMode = EasingMode.EaseOut
    },
    .CloseAnimationDuration = 0.3R,
    .ShowAnimationType = CalloutAnimation.Move,
    .CloseAnimationType = CalloutAnimation.Move
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-features-popupusage-animations-example_5_setting_move_animation-vb

        ' >> radcallout-features-popupusage-animations-example_6_setting_fadeandmove_animation-vb
        Private Sub RadButton_Click4(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout",
                .CalloutType = CalloutType.Kaboom
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top,
    .ShowAnimationDuration = 0.55R,
    .ShowAnimationEasing = New BounceEase() With {
        .EasingMode = EasingMode.EaseOut,
        .Bounces = 20,
        .Bounciness = 5
    },
    .CloseAnimationEasing = New CircleEase() With {
        .EasingMode = EasingMode.EaseOut
    },
    .CloseAnimationDuration = 0.3R,
    .ShowAnimationType = CalloutAnimation.FadeAndMove,
    .CloseAnimationType = CalloutAnimation.FadeAndMove
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-features-popupusage-animations-example_6_setting_fadeandmove_animation-vb

        ' >> radcallout-features-popupusage-animations-example_7_setting_reveal_animation-vb
        Private Sub RadButton_Click5(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout",
                .CalloutType = CalloutType.Rectangle
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top,
    .ShowAnimationDuration = 0.55R,
    .ShowAnimationEasing = New BounceEase() With {
        .EasingMode = EasingMode.EaseOut,
        .Bounces = 20,
        .Bounciness = 5
    },
    .CloseAnimationEasing = New CircleEase() With {
        .EasingMode = EasingMode.EaseOut
    },
    .CloseAnimationDuration = 0.3R,
    .ShowAnimationType = CalloutAnimation.Reveal,
    .CloseAnimationType = CalloutAnimation.Reveal
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-features-popupusage-animations-example_7_setting_reveal_animation-vb

        ' >> radcallout-features-popupusage-animations-example_8_setting_fadeandreveal_animation-vb
        Private Sub RadButton_Click6(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout",
                .CalloutType = CalloutType.RoundedRectangle
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top,
    .ShowAnimationDuration = 0.55R,
    .ShowAnimationEasing = New BounceEase() With {
        .EasingMode = EasingMode.EaseOut,
        .Bounces = 20,
        .Bounciness = 5
    },
    .CloseAnimationEasing = New CircleEase() With {
        .EasingMode = EasingMode.EaseOut
    },
    .CloseAnimationDuration = 0.3R,
    .ShowAnimationType = CalloutAnimation.FadeAndReveal,
    .CloseAnimationType = CalloutAnimation.FadeAndReveal
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-features-popupusage-animations-example_8_setting_fadeandreveal_animation-vb

        ' >> radcallout-features-popupusage-animations-example_9_setting_scale_animation-vb
        Private Sub RadButton_Click7(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout",
                .CalloutType = CalloutType.Cloud
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top,
    .ShowAnimationDuration = 0.55R,
    .ShowAnimationEasing = New BounceEase() With {
        .EasingMode = EasingMode.EaseOut,
        .Bounces = 20,
        .Bounciness = 5
    },
    .CloseAnimationEasing = New CircleEase() With {
        .EasingMode = EasingMode.EaseOut
    },
    .CloseAnimationDuration = 0.3R,
    .ShowAnimationType = CalloutAnimation.Scale,
    .CloseAnimationType = CalloutAnimation.Scale
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-features-popupusage-animations-example_9_setting_scale_animation-vb

        ' >> radcallout-features-popupusage-animations-example_10_setting_fadeandscale_animation-vb
        Private Sub RadButton_Click8(sender As Object, e As RoutedEventArgs)
            Dim callout As RadCallout = New RadCallout() With {
                .Background = Brushes.DeepSkyBlue,
                .Content = "My Callout",
                .CalloutType = CalloutType.Ellipse
            }

            Dim settings As CalloutPopupSettings = New CalloutPopupSettings() With {
    .Placement = Controls.Primitives.PlacementMode.Top,
    .ShowAnimationDuration = 0.55R,
    .ShowAnimationEasing = New BounceEase() With {
        .EasingMode = EasingMode.EaseOut,
        .Bounces = 20,
        .Bounciness = 5
    },
    .CloseAnimationEasing = New CircleEase() With {
        .EasingMode = EasingMode.EaseOut
    },
    .CloseAnimationDuration = 0.3R,
    .ShowAnimationType = CalloutAnimation.FadeAndScale,
    .CloseAnimationType = CalloutAnimation.FadeAndScale
}

            Call CalloutPopupService.Show(callout, TryCast(sender, FrameworkElement), settings)
        End Sub
        ' << radcallout-features-popupusage-animations-example_10_setting_fadeandscale_animation-vb


    End Class
End Namespace
