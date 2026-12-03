Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesWatermark
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly editor As RadRichTextBox = New RadRichTextBox()

        Private Sub SetWatermarks(uri As Uri)
            ' >> radrichtextbox-features-watermark-block_1-vb
            editor.SetWatermark(PredefinedWatermarkType.Confidential)
            ' << radrichtextbox-features-watermark-block_1-vb

            ' >> radrichtextbox-features-watermark-block_2-vb
            Dim textSettings As WatermarkTextSettings = New WatermarkTextSettings()
            textSettings.Text = "Purple Watermark"
            textSettings.RotateAngle = 30
            textSettings.Opacity = 1
            textSettings.ForegroundColor = Colors.Purple

            editor.SetWatermarkText(textSettings)
            ' << radrichtextbox-features-watermark-block_2-vb

            ' >> radrichtextbox-features-watermark-block_3-vb
            Dim imageSettings As WatermarkImageSettings = New WatermarkImageSettings()
            imageSettings.UriSource = uri
            imageSettings.Size = New Size(500, 665)

            editor.SetWatermarkImage(imageSettings)
            ' << radrichtextbox-features-watermark-block_3-vb
        End Sub

    End Class
End Namespace
