Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TabbedWindow
    Public Partial Class HowtoPrepareCustomNewWindow
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabbedwindow-howto-prepare-custom-new-window-block_1-vb
        Public Partial Class CustomTabbedWindow
            Inherits RadTabbedWindow
            Protected Overrides Function PrepareNewWindow() As RadTabbedWindow
                Dim window = New CustomTabbedWindow()
                Return window
            End Function
        End Class
        ' << radtabbedwindow-howto-prepare-custom-new-window-block_1-vb

    End Class
End Namespace
