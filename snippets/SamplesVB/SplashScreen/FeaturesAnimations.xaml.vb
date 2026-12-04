Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.Animation

Namespace WpfApplication.SamplesCS.SplashScreen
    Public Partial Class FeaturesAnimations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radsplashscreen-features-animations-block_1-vb
            RadSplashScreenManager.ShowAnimation = New ScaleAnimation() With {
                .MinScale = 0.1,
                .MaxScale = 0.9,
                .Duration = TimeSpan.FromSeconds(2)
            }
            RadSplashScreenManager.HideAnimation = New ScaleAnimation() With {
                .MinScale = 0.9,
                .MaxScale = 0.1,
                .Duration = TimeSpan.FromSeconds(2)
            }

            If Not RadSplashScreenManager.IsSplashScreenActive Then
                Call RadSplashScreenManager.Show()
            End If
            ' << radsplashscreen-features-animations-block_1-vb
        End Sub

        Private Sub Block2Method()
            ' >> radsplashscreen-features-animations-block_2-vb
            RadSplashScreenManager.ShowAnimation = Nothing
            RadSplashScreenManager.HideAnimation = Nothing

            If Not RadSplashScreenManager.IsSplashScreenActive Then
                Call RadSplashScreenManager.Show()
            End If
            ' << radsplashscreen-features-animations-block_2-vb
        End Sub

        Private Sub Block3Method()
            ' >> radsplashscreen-features-animations-block_3-vb
            RadSplashScreenManager.ShowAnimation = New FadeAnimation With {
                .SpeedRatio = 0.2R
            }
            RadSplashScreenManager.HideAnimation = New FadeAnimation With {
                .SpeedRatio = 0.8R
            }

            If Not RadSplashScreenManager.IsSplashScreenActive Then
                Call RadSplashScreenManager.Show()
            End If
            ' << radsplashscreen-features-animations-block_3-vb
        End Sub

    End Class
End Namespace
