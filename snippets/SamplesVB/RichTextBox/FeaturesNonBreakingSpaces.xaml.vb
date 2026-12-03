Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesNonBreakingSpaces
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub InsertNonBreakingSpace()
            ' >> radrichtextbox-features-non-breaking-spaces-block_1-vb

            radRichTextBox.InsertNonBreakingSpace()
            ' << radrichtextbox-features-non-breaking-spaces-block_1-vb
        End Sub

    End Class
End Namespace
