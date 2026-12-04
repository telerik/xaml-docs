Imports System.Windows

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesHistory
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspreadsheet-features-history-block_2-vb
        Private Sub OnUndoButtonClicked(sender As Object, e As RoutedEventArgs)
            Me.radSpreadsheet.Workbook.History.Undo()
        End Sub

        Private Sub OnRedoButtonClicked(sender As Object, e As RoutedEventArgs)
            Me.radSpreadsheet.Workbook.History.Redo()
        End Sub
        ' << radspreadsheet-features-history-block_2-vb

    End Class
End Namespace
