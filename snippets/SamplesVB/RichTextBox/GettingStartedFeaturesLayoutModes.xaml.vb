Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class GettingStartedFeaturesLayoutModes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetLayoutMode()
            ' >> radrichtextbox-getting-started-features-layout-modes-block_2-vb
            Me.radRichTextBox.LayoutMode = DocumentLayoutMode.Paged
            ' << radrichtextbox-getting-started-features-layout-modes-block_2-vb
        End Sub

    End Class
End Namespace
