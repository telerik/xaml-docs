Imports System.IO
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class SaveAs
        Inherits Window
        Private pdfViewer As RadPdfViewer
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-save-as-block_2-vb

            pdfViewer.CommandDescriptors.SaveAsCommandDescriptor.Command.Execute(Nothing)
            ' << radpdfviewer-save-as-block_2-vb

            ' >> radpdfviewer-save-as-block_3-vb

            pdfViewer.Save(New FileStream("Sample.pdf", FileMode.CreateNew))
            ' << radpdfviewer-save-as-block_3-vb
        End Sub



    End Class
End Namespace
