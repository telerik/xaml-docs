Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesFieldsAndDocumentVariablesDocumentVariables
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly editor As RadRichTextBox = New RadRichTextBox()

        Private Sub WorkWithDocumentVariables()
            ' >> radrichtextbox-features-fields-and-document-variables-document-variables-block_1-vb
            ' << radrichtextbox-features-fields-and-document-variables-document-variables-block_1-vb
            Dim documentVariables = editor.Document.DocumentVariables

            ' >> radrichtextbox-features-fields-and-document-variables-document-variables-block_2-vb
            editor.Document.DocumentVariables.Add("Name", "Andrew Fuller")
            editor.Document.DocumentVariables("Job") = "Software Engineer"
            ' << radrichtextbox-features-fields-and-document-variables-document-variables-block_2-vb

            ' >> radrichtextbox-features-fields-and-document-variables-document-variables-block_3-vb
            editor.Document.DocumentVariables.Remove("Name")
            ' << radrichtextbox-features-fields-and-document-variables-document-variables-block_3-vb

            ' >> radrichtextbox-features-fields-and-document-variables-document-variables-block_4-vb
            Dim docVariable As DocumentVariableField = New DocumentVariableField() With {
                        .VariableName = "Name"
                    }
            editor.InsertField(docVariable)
            ' << radrichtextbox-features-fields-and-document-variables-document-variables-block_4-vb
        End Sub

    End Class
End Namespace
