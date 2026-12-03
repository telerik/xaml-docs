Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Input
Imports Telerik.Windows.Controls.Animation
Imports Telerik.Windows.Controls.SplashScreen

Namespace WpfApplication.SamplesCS.SplashScreen
    Public Partial Class FeaturesSplashscreenmanager
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radsplashscreen-features-splashscreenmanager-block_1-vb
            Call RadSplashScreenManager.Show()
            ' << radsplashscreen-features-splashscreenmanager-block_1-vb
        End Sub

        Private Sub Block2Method()
            ' >> radsplashscreen-features-splashscreenmanager-block_2-vb
            Call RadSplashScreenManager.Close()
            ' << radsplashscreen-features-splashscreenmanager-block_2-vb
        End Sub

        Private Sub Block3Method()
            ' >> radsplashscreen-features-splashscreenmanager-block_3-vb
            RadSplashScreenManager.StartupPosition = New Point(100, 100)
            RadSplashScreenManager.SplashScreenDataContext = "This is the new data context."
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
            ' << radsplashscreen-features-splashscreenmanager-block_3-vb
        End Sub

        Private Sub Block4Method()
            ' >> radsplashscreen-features-splashscreenmanager-block_4-vb
            Dim dataContext = CType(RadSplashScreenManager.SplashScreenDataContext, SplashScreenDataContext)
            dataContext.ImagePath = "/SplashScreenWPFApplication;component/Images/splash-screen-image.png"
            dataContext.Content = "Loading... 45%"
            dataContext.IsIndeterminate = False
            dataContext.MinValue = 0
            dataContext.MaxValue = 100
            dataContext.ProgressValue = 45
            dataContext.Footer = "Copyright © 2020, Progress Software Corporation"
            dataContext.MouseCursor = Cursors.Cross

            If Not RadSplashScreenManager.IsSplashScreenActive Then
                Call RadSplashScreenManager.Show()
            End If
            ' << radsplashscreen-features-splashscreenmanager-block_4-vb
        End Sub

    End Class
End Namespace
