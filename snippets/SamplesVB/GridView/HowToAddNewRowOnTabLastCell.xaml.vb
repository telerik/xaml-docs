Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Windows.Input
Imports Telerik.Windows.Controls.GridView
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HowToAddNewRowOnTabLastCell
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-how-to-add-new-row-on-tab-last-cell-example_1_handling_the_tab_key-vb
        Public Class CustomKeyboardCommandProvider
            Inherits DefaultKeyboardCommandProvider
            Private parentGrid As RadGridView

            Public Sub New(dataControl As GridViewDataControl)
                MyBase.New(dataControl)
                parentGrid = CType(dataControl, RadGridView)
            End Sub

            Public Overrides Function ProvideCommandsForKey(key As Key) As IEnumerable(Of ICommand)
                Dim commandsToExecute As List(Of ICommand) = MyBase.ProvideCommandsForKey(key).ToList()

                ' check if the tab key was hit
                If key = Key.Tab Then
                    ' get the last column index
                    Dim lastcolumnIndex = parentGrid.Columns.Count - 1
                    ' check if the current column is the last one
                    Dim isLastColumn = parentGrid.CurrentCell.Column Is parentGrid.Columns(lastcolumnIndex)

                    ' get the last row index
                    Dim lastRowIndex = parentGrid.Items.Count - 1
                    ' check if the current row is the last one
                    Dim isLastRow = parentGrid.Items.IndexOf(parentGrid.SelectedItem) = lastRowIndex

                    ' check if we're at the last cell
                    If isLastColumn AndAlso isLastRow Then
                        ' remove all commands to execute
                        commandsToExecute.Clear()

                        ' commit any changes if we're on the last column of the newest row
                        If parentGrid.Items.IsAddingNew Then
                            commandsToExecute.Add(RadGridViewCommands.CommitEdit)
                        End If

                        ' insert the new row and set it's focus to the first cell
                        commandsToExecute.Add(RadGridViewCommands.BeginInsert)
                        parentGrid.CurrentColumn = parentGrid.Columns(0)
                    End If
                End If

                Return commandsToExecute
            End Function
        End Class
        ' << radgridview-how-to-add-new-row-on-tab-last-cell-example_1_handling_the_tab_key-vb
    End Class
End Namespace
