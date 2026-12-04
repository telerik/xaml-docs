Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.StructuredDocumentTags

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesContentControlsWorkingWithContentControls
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly radRichTextBox As RadRichTextBox = New RadRichTextBox()

        Private Sub EnumerateAndUpdateContentControls()
            ' >> radrichtextbox-features-content-controls-working-with-content-controls-block_1-vb

            Dim content_controls As IEnumerable(Of SdtRangeStart) = radRichTextBox.Document.GetAnnotationMarkersOfType(Of SdtRangeStart)()
            For Each item In content_controls
                Console.WriteLine("Type: {0} ID:{1}", item.SdtProperties.Type, item.SdtProperties.ID)
            Next
            ' << radrichtextbox-features-content-controls-working-with-content-controls-block_1-vb

            ' >> radrichtextbox-features-content-controls-working-with-content-controls-block_2-vb

            For Each item In content_controls
                If item.SdtProperties.Type = SdtType.ComboBox Then
                    Dim properties As ComboBoxProperties = TryCast(item.SdtProperties, ComboBoxProperties)

                    Dim newItem As ListItem = New ListItem()
                    newItem.DisplayText = "New Item Text"

                    properties.Items.Add(newItem)
                End If
            Next
            ' << radrichtextbox-features-content-controls-working-with-content-controls-block_2-vb
        End Sub

        Private Sub InsertDefaultContentControl()
            ' >> radrichtextbox-features-content-controls-working-with-content-controls-block_3-vb

            radRichTextBox.InsertStructuredDocumentTag()
            ' OR
            Dim editor As RadDocumentEditor = New RadDocumentEditor(radRichTextBox.Document)
            editor.InsertStructuredDocumentTag()
            ' << radrichtextbox-features-content-controls-working-with-content-controls-block_3-vb
        End Sub

        Private Sub InsertCheckBoxContentControl()
            ' >> radrichtextbox-features-content-controls-working-with-content-controls-block_4-vb

            radRichTextBox.InsertStructuredDocumentTag(SdtType.CheckBox)
            ' OR
            Dim editor As RadDocumentEditor = New RadDocumentEditor(radRichTextBox.Document)
            editor.InsertStructuredDocumentTag(SdtType.CheckBox)
            ' << radrichtextbox-features-content-controls-working-with-content-controls-block_4-vb
        End Sub

        Private Sub InsertLockedContentControl()
            ' >> radrichtextbox-features-content-controls-working-with-content-controls-block_5-vb

            Dim sdtProperties As SdtProperties = New SdtProperties(SdtType.RichText) With {
                .[Alias] = "AliasName",
                .Lock = Lock.SdtContentLocked
                        }
            radRichTextBox.InsertStructuredDocumentTag(sdtProperties)
            ' OR
            Dim editor As RadDocumentEditor = New RadDocumentEditor(radRichTextBox.Document)
            editor.InsertStructuredDocumentTag(sdtProperties)
            ' << radrichtextbox-features-content-controls-working-with-content-controls-block_5-vb
        End Sub

    End Class
End Namespace
