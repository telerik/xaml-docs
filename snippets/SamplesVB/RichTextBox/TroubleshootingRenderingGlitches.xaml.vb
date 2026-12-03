Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.UI.TextBlocks

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class TroubleshootingRenderingGlitches
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub ConfigureTextRendering()
            ' >> radrichtextbox-troubleshooting-rendering-glitches-block_1-vb

            radRichTextBox.TextRenderingMode = TextBlockRenderingMode.TextBlockWithPropertyCaching
            ' << radrichtextbox-troubleshooting-rendering-glitches-block_1-vb
        End Sub

    End Class
End Namespace
