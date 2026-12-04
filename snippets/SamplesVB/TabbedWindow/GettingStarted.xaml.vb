Imports Telerik.Windows.Controls
Imports System.Windows

Namespace TabbedWindowGettingStartedWindow
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()

        End Sub

        ' >> radtabbedwindow-getting-started-block_5-vb
        Public Partial Class App
            Inherits Application
            Public Sub New()
                Dim tabbedWindow = New Global.GettingStarted.TabbedWindow()
                tabbedWindow.Header = "My Tabbed Window"
                tabbedWindow.Height = 400
                tabbedWindow.Width = 600
                tabbedWindow.Show()
            End Sub
        End Class
        ' << radtabbedwindow-getting-started-block_5-vb

    End Class
End Namespace

Namespace GettingStarted
    ' >> radtabbedwindow-getting-started-block_3-vb
    Public Partial Class TabbedWindow
        Inherits RadTabbedWindow
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' << radtabbedwindow-getting-started-block_3-vb
End Namespace
