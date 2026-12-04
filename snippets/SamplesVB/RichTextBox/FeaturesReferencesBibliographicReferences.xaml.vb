Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Model.BibliographicReferences

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesReferencesBibliographicReferences
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly editor As RadRichTextBox = New RadRichTextBox()
        Private ReadOnly Property BibliographicStyles As IDictionary(Of String, BibliographicReferenceStyleBase)
            Get
                Return editor.Document.BibliographicStyles
            End Get
        End Property

        Private Sub InsertBibliographicReferences()
            ' >> radrichtextbox-features-references-bibliographic-references-block_1-vb
            Dim bibliographicSource As BibliographicSource = New BibliographicSource("test")
            bibliographicSource.Author = "authorTest"
            bibliographicSource.Title = "titleTest"
            bibliographicSource.Editor = "editorTest"
            bibliographicSource.SourceType = BibliographicSourceType.Book
            editor.Document.BibliographicSources.Add(bibliographicSource)
            ' << radrichtextbox-features-references-bibliographic-references-block_1-vb

            ' >> radrichtextbox-features-references-bibliographic-references-block_2-vb
            Dim APAFifthEdition As APAFifthEditionStyle = New APAFifthEditionStyle()
            BibliographicStyles.Add(APAFifthEdition.Key, APAFifthEdition)

            Dim HarvardAnglia2008 As HarvardAnglia2008Style = New HarvardAnglia2008Style()
            BibliographicStyles.Add(HarvardAnglia2008.Key, HarvardAnglia2008)

            Dim ISO690_FirstElementAndDate As ISO690_FirstElementAndDateStyle = New ISO690_FirstElementAndDateStyle()
            BibliographicStyles.Add(ISO690_FirstElementAndDate.Key, ISO690_FirstElementAndDate)
            ' << radrichtextbox-features-references-bibliographic-references-block_2-vb

            ' >> radrichtextbox-features-references-bibliographic-references-block_3-vb
            Dim citationField As CitationField = New CitationField()
            citationField.SourceName = "test"
            editor.InsertField(citationField, FieldDisplayMode.Result)
            ' << radrichtextbox-features-references-bibliographic-references-block_3-vb

            ' >> radrichtextbox-features-references-bibliographic-references-block_4-vb
            Dim bibliographyField As BibliographyField = New BibliographyField()
            editor.InsertField(bibliographyField, FieldDisplayMode.Result)
            ' << radrichtextbox-features-references-bibliographic-references-block_4-vb

            ' >> radrichtextbox-features-references-bibliographic-references-block_5-vb
            editor.ChangeBibliographicStyle(New HarvardAnglia2008Style())
            ' << radrichtextbox-features-references-bibliographic-references-block_5-vb
        End Sub

    End Class
End Namespace
