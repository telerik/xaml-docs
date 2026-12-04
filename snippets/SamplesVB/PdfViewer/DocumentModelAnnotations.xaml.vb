Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Documents.Fixed.Model.Annotations.EventArgs
Imports Telerik.Documents.Fixed.Model.Annotations
Imports Telerik.Documents.Fixed.Model.Actions
Imports System.Diagnostics
Imports Telerik.Documents.Fixed.Model
Imports System.Collections.Generic
Imports Telerik.Documents.Fixed.Model.Navigation
Imports System.Linq

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class DocumentModelAnnotations
        Inherits Window
        Private pdfViewer As RadPdfViewer

        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-document-model-annotations-block_6-vb
            Dim destination As Destination = New Location() With {
                .Page = pdfViewer.Document.Pages(2),
                .Left = 0,
                .Top = 0,
                .Zoom = 1
            }
            pdfViewer.GoToDestination(destination)
            ' << radpdfviewer-document-model-annotations-block_6-vb
        End Sub

        ' >> radpdfviewer-document-model-annotations-block_1-vb
        Private Sub viewer_AnnotationClicked(sender As Object, e As AnnotationEventArgs)
            Dim l As Link = TryCast(e.Annotation, Link)
            If l Is Nothing Then
                Return
            End If
            Dim a As UriAction = TryCast(l.Actions.FirstOrDefault(Function(x) TypeOf x Is UriAction), UriAction)
            If a Is Nothing Then
                Return
            End If
            Call MessageBox.Show(a.Uri.ToString())
            e.Handled = True
        End Sub
        ' << radpdfviewer-document-model-annotations-block_1-vb

        ' >> radpdfviewer-document-model-annotations-block_2-vb
        Private Sub RadPdfViewer_HyperlinkClicked(sender As Object, e As Telerik.Windows.Documents.Fixed.HyperlinkClickedEventArgs)
            If e.Url.EndsWith("exe") Then
                e.Handled = True
                Dim Result = MessageBox.Show("You are about to open an executable file. Do you want to proceed?", "Possible unsafe link", MessageBoxButton.YesNo, MessageBoxImage.Question)

                If Result = MessageBoxResult.Yes Then
                    Call Process.Start(New ProcessStartInfo() With {
    .FileName = e.Url,
    .UseShellExecute = True
})
                End If
            End If
        End Sub
        ' << radpdfviewer-document-model-annotations-block_2-vb

        ' >> radpdfviewer-document-model-annotations-block_3-vb
        Private Iterator Function GetAllLinks(document As RadFixedDocument) As IEnumerable(Of Link)
            For Each a In document.Annotations
                Dim l As Link = TryCast(a, Link)
                If l IsNot Nothing Then
                    Yield l
                End If
            Next
        End Function
        ' << radpdfviewer-document-model-annotations-block_3-vb

        ' >> radpdfviewer-document-model-annotations-block_4-vb
        Private Iterator Function GetAllBookmarks(document As RadFixedDocument) As IEnumerable(Of Destination)
            For Each a In document.Annotations
                Dim l As Link = TryCast(a, Link)
                If l IsNot Nothing AndAlso l.Destination IsNot Nothing Then
                    Yield l.Destination
                End If
            Next
        End Function
        ' << radpdfviewer-document-model-annotations-block_4-vb

        ' >> radpdfviewer-document-model-annotations-block_5-vb
        Private Sub GoToDestination(destination As Destination)
            pdfViewer.GoToDestination(destination)
        End Sub
        ' << radpdfviewer-document-model-annotations-block_5-vb



    End Class
End Namespace
