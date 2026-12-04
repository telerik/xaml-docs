Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Documents.UI

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class UiDocumentPresenters
        Inherits Window
        Private radPdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()

            ' >> radpdfviewer-ui-document-presenters-block_1-vb
            radPdfViewer.FixedDocumentPresenter = radPdfViewer.GetRegisteredPresenter(FixedDocumentPresenterNames.FixedDocumentPagesPresenter)
            ' << radpdfviewer-ui-document-presenters-block_1-vb

            ' >> radpdfviewer-ui-document-presenters-block_2-vb
            radPdfViewer.FixedDocumentPresenter = radPdfViewer.GetRegisteredPresenter(FixedDocumentPresenterNames.FixedDocumentSinglePageViewPresenter)
            ' << radpdfviewer-ui-document-presenters-block_2-vb
        End Sub



    End Class
End Namespace
