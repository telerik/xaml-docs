Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Spreadsheet.Worksheets
Imports System
Imports Telerik.Documents.Spreadsheet.PropertySystem
Imports System.Diagnostics

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private radSpreadsheet As RadSpreadsheet

        ' >> radspreadsheet-events-block_2-vb

        Public Sub AttachToMessageShowingEvent()
            AddHandler radSpreadsheet.MessageShowing, AddressOf radSpreadsheet_MessageShowing
        End Sub

        Private Sub radSpreadsheet_MessageShowing(sender As Object, e As Telerik.Windows.Controls.Spreadsheet.MessageShowingEventArgs)
            If e.NotificationType = Telerik.Windows.Controls.Spreadsheet.Dialogs.MessageBoxNotificationType.ProtectedWorksheetError Then
                e.IsHandled = True
            End If
        End Sub
        ' << radspreadsheet-events-block_2-vb

        ' >> radspreadsheet-events-block_4-vb
        Private Sub radSpreadsheet_WorkbookCommandExecuting(sender As Object, e As Telerik.Documents.Spreadsheet.Commands.CommandExecutingEventArgs)
            If Equals(e.CommandName, "AddShapeCommand") Then
                e.Cancel()
            End If
        End Sub
        ' << radspreadsheet-events-block_4-vb

        ' >> radspreadsheet-events-block_5-vb
        Private Sub RadSpreadsheet_ActiveSheetEditorChanged(sender As Object, e As EventArgs)
            Dim editor = CType(radSpreadsheet.ActiveSheetEditor, RadWorksheetEditor)
            AddHandler editor.HyperlinkClicked, AddressOf RadWorksheetEditor_HyperlinkClicked
        End Sub

        Private Sub RadWorksheetEditor_HyperlinkClicked(sender As Object, e As MouseHandlers.HyperlinkClickedEventArgs)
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
        ' << radspreadsheet-events-block_5-vb

        ' >> radspreadsheet-events-block_6-vb
        Private Sub RadWorksheetEditor_HyperlinkClicked1(sender As Object, e As MouseHandlers.HyperlinkClickedEventArgs)
            Dim cellIndex = e.CellIndex
        End Sub
        ' << radspreadsheet-events-block_6-vb

        ' >> radspreadsheet-events-block_7-vb
        Public Sub AttachToCellPropertyChangedEvent()
            AddHandler radSpreadsheet.ActiveWorksheet.Cells.CellPropertyChanged, AddressOf Cells_CellPropertyChanged
        End Sub

        Private Sub Cells_CellPropertyChanged(sender As Object, e As CellPropertyChangedEventArgs)
            If e.Property Is CellPropertyDefinitions.FillProperty Then
                MessageBox.Show("The fill of a cell was changed!")
            End If
        End Sub
        ' << radspreadsheet-events-block_7-vb

    End Class
End Namespace
