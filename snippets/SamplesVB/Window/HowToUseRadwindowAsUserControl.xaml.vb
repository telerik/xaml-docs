Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadWindowCode
    Public Partial Class HowToUseRadwindowAsUserControl
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radwindow-how-to-use-radwindow-as-user-control-block_3-vb
        Public Partial Class MainWindow
            Inherits RadWindow
            ' other code
        End Class
        ' << radwindow-how-to-use-radwindow-as-user-control-block_3-vb

        Private Sub WrapperClass()
            ' >> radwindow-how-to-use-radwindow-as-user-control-block_5-vb
            Dim window As MainWindow = New MainWindow()
            window.Show()
            ' << radwindow-how-to-use-radwindow-as-user-control-block_5-vb
        End Sub


        ' >> radwindow-how-to-use-radwindow-as-user-control-block_8-vb
        Public Partial Class App
            Inherits Application
            Protected Overrides Sub OnStartup(e As StartupEventArgs)
                Dim window As MainWindow = New MainWindow()
                window.Show()
            End Sub
        End Class
        ' << radwindow-how-to-use-radwindow-as-user-control-block_8-vb

    End Class
End Namespace
