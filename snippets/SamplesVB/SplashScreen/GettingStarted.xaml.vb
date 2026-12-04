Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Threading
Imports Telerik.Windows.Controls.SplashScreen
Imports RadSplashScreenTest

Namespace WpfApplication.SamplesCS.SplashScreen
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radsplashscreen-getting-started-block_1-vb
        Public Partial Class App
            Inherits Application
            Protected Overrides Sub OnStartup(e As StartupEventArgs)
                Dim dataContext = CType(RadSplashScreenManager.SplashScreenDataContext, SplashScreenDataContext)
                dataContext.ImagePath = "/SplashScreenWPFApplication;component/Images/splashscreen-for-wpf-image.png"
                dataContext.Content = "Loading Application"
                dataContext.Footer = "This is the footer."

                Call RadSplashScreenManager.Show()

                Thread.Sleep(7000)

                Call RadSplashScreenManager.Close()

                MyBase.OnStartup(e)
            End Sub
        End Class
        ' << radsplashscreen-getting-started-block_1-vb

        ' >> radsplashscreen-getting-started-block_3-vb
        Public Class MyUserControlViewModel
            Public Property Text As String
            Public Property Width As Double
            Public Property Height As Double
        End Class
        ' << radsplashscreen-getting-started-block_3-vb

        Private Sub Block4Method()
            ' >> radsplashscreen-getting-started-block_4-vb
            RadSplashScreenManager.SplashScreenDataContext = New MyUserControlViewModel() With {
                .Text = "Loading applicaiton...",
                .Width = 150,
                .Height = 150
            }
            Call RadSplashScreenManager.Show(Of MyUserControl)()
            ' << radsplashscreen-getting-started-block_4-vb
        End Sub

    End Class
End Namespace
