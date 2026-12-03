Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Watermarktextbox
    Public Partial Class EmbeddedLabel
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private watermarkTextBox As RadWatermarkTextBox = New RadWatermarkTextBox()

        Private Sub CheckLabelFloated()
            ' >> radwatermarktextbox-embedded-label-block_3-vb
            Dim isLabelFloated = watermarkTextBox.IsLabelFloated
            ' << radwatermarktextbox-embedded-label-block_3-vb
        End Sub

    End Class
End Namespace
