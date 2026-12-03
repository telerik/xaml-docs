Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class GettingStartedFeaturesFormattingApi
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-getting-started-features-formatting-api-block_3-vb
        Private Sub BoldButton_Click(sender As Object, e As RoutedEventArgs)
            Me.radRichTextBox.ToggleBold()
        End Sub
        ' << radrichtextbox-getting-started-features-formatting-api-block_3-vb

        Private Sub InsertAndCopyFragments(fragment As DocumentFragment, radDocument As RadDocument)
            ' >> radrichtextbox-getting-started-features-formatting-api-block_5-vb
            Me.radRichTextBox.ActiveDocumentEditor.Insert("text")
            ' << radrichtextbox-getting-started-features-formatting-api-block_5-vb

            ' >> radrichtextbox-getting-started-features-formatting-api-block_6-vb
            Me.radRichTextBox.InsertFragment(fragment)
            ' << radrichtextbox-getting-started-features-formatting-api-block_6-vb

            ' >> radrichtextbox-getting-started-features-formatting-api-block_8-vb
            Dim fragmentFromDocument As DocumentFragment = New DocumentFragment(radDocument)
            ' << radrichtextbox-getting-started-features-formatting-api-block_8-vb

            ' >> radrichtextbox-getting-started-features-formatting-api-block_10-vb
            Dim fragmentFromSelection As DocumentFragment = radDocument.Selection.CopySelectedDocumentElements()
            ' << radrichtextbox-getting-started-features-formatting-api-block_10-vb
        End Sub

    End Class
End Namespace
