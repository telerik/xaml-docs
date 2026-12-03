Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Threading
Imports Telerik.Windows.Controls.SplashScreen

Namespace WpfApplication.SamplesCS.SplashScreen
    Public Partial Class FeaturesProgressBar
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1Method()
            ' >> radsplashscreen-features-progress-bar-block_1-vb
            Dim dataContext = CType(RadSplashScreenManager.SplashScreenDataContext, SplashScreenDataContext)
            dataContext.Footer = "Filling Up Loading Bar"

            dataContext.IsIndeterminate = False
            dataContext.MinValue = 0
            dataContext.MaxValue = 100

            Call RadSplashScreenManager.Show()

            For i = 0 To 99
                dataContext.ProgressValue = i
                Thread.Sleep(150)
            Next

            Call RadSplashScreenManager.Close()
            ' << radsplashscreen-features-progress-bar-block_1-vb
        End Sub

        Private Sub Block2Method()
            ' >> radsplashscreen-features-progress-bar-block_2-vb
            Dim dataContext = CType(RadSplashScreenManager.SplashScreenDataContext, SplashScreenDataContext)
            dataContext.IsProgressBarVisible = False
            ' << radsplashscreen-features-progress-bar-block_2-vb
        End Sub

    End Class
End Namespace
