Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Documents.Spreadsheet.Model

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesUiFreezePanes
        Inherits Window
        Private radSpreadsheet As RadSpreadsheet

        Public Sub New()
            Me.InitializeComponent()
            ' >> radspreadsheet-features-ui-freeze-panes-block_1-vb
            Dim worksheetEditor = radSpreadsheet.ActiveWorksheetEditor
            worksheetEditor.FreezePanes(New CellIndex(4, 1))
            ' << radspreadsheet-features-ui-freeze-panes-block_1-vb

            ' >> radspreadsheet-features-ui-freeze-panes-block_2-vb
            Dim worksheetEditor1 = radSpreadsheet.ActiveWorksheetEditor
            worksheetEditor.UnfreezePanes()
            ' << radspreadsheet-features-ui-freeze-panes-block_2-vb
        End Sub



    End Class
End Namespace
