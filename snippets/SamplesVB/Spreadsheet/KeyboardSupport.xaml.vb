Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input
Imports System
Imports Telerik.Windows.Controls.Spreadsheet.Worksheets.Commands
Imports Telerik.Documents.Spreadsheet.Model

Namespace WpfApplication.SamplesCS.Spreadsheet
    Public Partial Class KeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Example1
            Private radSpreadsheet As RadSpreadsheet

            ' >> radspreadsheet-keyboard-support-block_1-vb

            Private Sub RadSpreadsheet_ActiveSheetEditorChanged(sender As Object, e As EventArgs)
                Dim worksheetEditor = radSpreadsheet.ActiveWorksheetEditor

                If radSpreadsheet.ActiveWorksheetEditor IsNot Nothing Then
                    worksheetEditor.KeyBindings.RegisterCommand(worksheetEditor.Commands.UpdateActiveSelectionRangeCommand, Key.Enter, ModifierKeys.None, MovementType.MoveToNextColumn)
                End If
            End Sub

            ' << radspreadsheet-keyboard-support-block_1-vb
        End Class

        Private Class Example2
            Private radSpreadsheet As RadSpreadsheet

            ' >> radspreadsheet-keyboard-support-block_2-vb

            Private Sub RadSpreadsheet_ActiveSheetEditorChanged(sender As Object, e As EventArgs)
                Dim worksheetEditor = radSpreadsheet.ActiveWorksheetEditor
                If worksheetEditor IsNot Nothing Then
                    Dim customPasteCommand As ICommand = New DelegateCommand(Sub(parameter) MessageBox.Show("Custom paste command is executed!"))
                    worksheetEditor.KeyBindings.RegisterCommand(customPasteCommand, Key.V, ModifierKeys.Control, PasteType.Values)
                End If
            End Sub

            ' << radspreadsheet-keyboard-support-block_2-vb
        End Class

        Private Class Example3
            Private radSpreadsheet As RadSpreadsheet

            ' >> radspreadsheet-keyboard-support-block_3-vb

            Private Sub RadSpreadsheet_ActiveSheetEditorChanged(sender As Object, e As EventArgs)
                Dim worksheetEditor = radSpreadsheet.ActiveWorksheetEditor
                If worksheetEditor IsNot Nothing Then
                    worksheetEditor.KeyBindings.RegisterCommand(New DelegateCommand(Sub(p)
                                                                                    End Sub), Key.V, ModifierKeys.Control, PasteType.Values)
                End If
            End Sub

            ' << radspreadsheet-keyboard-support-block_3-vb
        End Class

    End Class
End Namespace
