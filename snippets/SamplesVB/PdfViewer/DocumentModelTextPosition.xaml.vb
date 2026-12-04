Imports Telerik.Windows.Controls
Imports Telerik.Windows.Documents.Fixed.Model
Imports Telerik.Windows.Documents.Fixed.Text

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class DocumentModelTextPosition
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-document-model-text-position-block_3-vb
            pdfViewer.Document.CaretPosition.MoveToEndOfDocument()
            ' << radpdfviewer-document-model-text-position-block_3-vb
        End Sub

        ' >> radpdfviewer-document-model-text-position-block_1-vb
        Public Sub New(document As RadFixedDocument)
        End Sub
        Public Sub New(page As RadFixedPage)
        End Sub
        Public Sub New(page As RadFixedPage, index As Integer)
        End Sub
        Public Sub New(position As TextPosition)
        End Sub
        ' << radpdfviewer-document-model-text-position-block_1-vb

        ' >> radpdfviewer-document-model-text-position-block_2-vb
        Public Function MoveToNextPosition() As Boolean
        End Function
        Public Function MoveToPreviousPosition() As Boolean
        End Function
        Public Function MoveToPosition(position As TextPosition) As Boolean
        End Function
        Public Function MoveToNextWord() As Boolean
        End Function
        Public Function MoveToPreviousWord() As Boolean
        End Function
        Public Function MoveToCurrentWordStart() As Boolean
        End Function
        Public Function MoveToCurrentWordEnd() As Boolean
        End Function
        Public Function MoveToLineStart() As Boolean
        End Function
        Public Function MoveToLineEnd() As Boolean
        End Function
        Public Function MoveLineUp() As Boolean
        End Function
        Public Function MoveLineDown() As Boolean
        End Function
        Public Function MoveToStartOfDocument() As Boolean
        End Function
        Public Function MoveToEndOfDocument() As Boolean
        End Function
        ' << radpdfviewer-document-model-text-position-block_2-vb
    End Class
End Namespace
