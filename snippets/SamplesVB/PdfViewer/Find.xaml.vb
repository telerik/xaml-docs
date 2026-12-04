Imports System.Windows
Imports Telerik.Documents.Fixed.Search
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class Find
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-find-block_1-vb
            Dim sampleText = "sample text"
            Dim textSearchOptions As TextSearchOptions = New TextSearchOptions(caseSensitive:=False, useRegularExpression:=False, wholeWordsOnly:=True)

            Dim searchResult = pdfViewer.Find(sampleText, textSearchOptions)
            ' << radpdfviewer-find-block_1-vb

            ' >> radpdfviewer-find-block_2-vb
            Dim searchResult1 = pdfViewer.FindAll(sampleText, textSearchOptions)
            ' << radpdfviewer-find-block_2-vb

            ' >> radpdfviewer-find-block_3-vb
            Dim searchResult2 = pdfViewer.FindPrevious(sampleText, textSearchOptions)
            ' << radpdfviewer-find-block_3-vb

            ' >> radpdfviewer-find-block_4-vb
            If searchResult IsNot SearchResult.NotFound Then
                Dim searchResultRange = searchResult.Range
                Dim searchResultAsText = searchResult.Result
            End If
            ' << radpdfviewer-find-block_4-vb

            ' >> radpdfviewer-find-block_5-vb
            Dim textSearchOptions2 As TextSearchOptions = New TextSearchOptions(caseSensitive:=False, useRegularExpression:=False, wholeWordsOnly:=False)
            ' << radpdfviewer-find-block_5-vb
        End Sub



    End Class
End Namespace
