Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ToolBar
    Public Partial Class HowtoEnableToolbarItems
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block2Wrapper()
            ' >> radtoolbar-howto-enable-toolbar-items-block_3-vb
            For Each o As Object In Me.toolbar.Items
                Dim control As Control = TryCast(o, Control)
                If control IsNot Nothing Then
                    control.IsEnabled = False
                End If
            Next
            ' << radtoolbar-howto-enable-toolbar-items-block_3-vb
        End Sub

    End Class
End Namespace
