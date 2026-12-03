Imports System.Windows

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class SpreadsheetUi
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radspreadsheet-spreadsheet-ui-block_6-vb
            Me.radSpreadsheet.WorksheetEditorContextMenu = Nothing
            ' << radspreadsheet-spreadsheet-ui-block_6-vb
        End Sub
    End Class
End Namespace
