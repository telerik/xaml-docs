Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radimageeditor-events-imageeditorloaded_event_handler-vb
        Private Sub RadImageEditorUI_ImageEditorLoaded(sender As Object, e As EventArgs)
            Dim ui = CType(sender, RadImageEditorUI)
            Dim imageEditor = ui.ImageEditor
        End Sub
        ' << radimageeditor-events-imageeditorloaded_event_handler-vb
    End Class
End Namespace
