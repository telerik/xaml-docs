Imports System.Windows
Imports Telerik.Windows.Controls.FixedDocumentViewersUI.Dialogs
Imports Telerik.Windows.Documents.Fixed.UI.Dialogs
Imports Telerik.Windows.Documents.Fixed.UI.Extensibility

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class UiFindDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpdfviewer-ui-find-dialog-block_1-vb
            Call ExtensibilityManager.RegisterFindDialog(New FindDialog())
            ' << radpdfviewer-ui-find-dialog-block_1-vb
        End Sub



        ' >> radpdfviewer-ui-find-dialog-block_3-vb
        Public Class CustomFindDialog
            Inherits Window
            Implements IFindDialog
            Public Sub ShowDialog(context As FindDialogContext) Implements IFindDialog.ShowDialog
                ' ...
            End Sub
        End Class
        ' << radpdfviewer-ui-find-dialog-block_3-vb

    End Class
End Namespace
