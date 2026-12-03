Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class FeaturesZooming
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radimageeditor-features-zooming-example_4_defining_scalefactorchanged_event_handler-vb
        Private Sub RadImageEditor_ScaleFactorChanged(sender As Object, e As EventArgs)
        End Sub
        ' << radimageeditor-features-zooming-example_4_defining_scalefactorchanged_event_handler-vb
    End Class
End Namespace
