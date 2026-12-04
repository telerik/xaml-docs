Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesFieldsAndDocumentVariablesFields
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub InsertAndUpdateField(fieldRangeStart As FieldRangeStart)
            ' >> radrichtextbox-features-fields-and-document-variables-fields-block_1-vb
            radRichTextBox.InsertField(New PageField())
            ' << radrichtextbox-features-fields-and-document-variables-fields-block_1-vb

            ' >> radrichtextbox-features-fields-and-document-variables-fields-block_2-vb
            radRichTextBox.UpdateField(fieldRangeStart)
            ' << radrichtextbox-features-fields-and-document-variables-fields-block_2-vb
        End Sub
    End Class
End Namespace
