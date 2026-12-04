Imports System.Windows
Imports Telerik.Windows.Controls.Spreadsheet.Worksheets

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class FeaturesCopyAndPaste
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radspreadsheet-features-copy-and-paste-block_2-vb
        Private Sub OnCopyCellsButtonClicked(sender As Object, e As RoutedEventArgs)
            Dim selection As Selection = Me.spreadsheet.ActiveWorksheetEditor.Selection

            Me.spreadsheet.CommandDescriptors.Copy.Command.Execute(selection)
        End Sub

        Private Sub OnPasteCellsButtonClicked(sender As Object, e As RoutedEventArgs)
            Me.spreadsheet.ActiveWorksheetEditor.Paste()
        End Sub
        ' << radspreadsheet-features-copy-and-paste-block_2-vb

    End Class
End Namespace
