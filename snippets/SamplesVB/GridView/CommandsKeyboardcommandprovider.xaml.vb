Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Windows.Input
Imports Telerik.Windows.Controls.GridView
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class CommandsKeyboardcommandprovider
        Inherits Window
        Private radGridView As RadGridView
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-commands-keyboardcommandprovider-block_2-vb
            radGridView.KeyboardCommandProvider = New CustomKeyboardCommandProvider(radGridView)
            ' << radgridview-commands-keyboardcommandprovider-block_2-vb
        End Sub

        ' >> radgridview-commands-keyboardcommandprovider-block_1-vb
        Public Class CustomKeyboardCommandProvider
            Inherits DefaultKeyboardCommandProvider
            Private parentGrid As GridViewDataControl

            Public Sub New(grid As GridViewDataControl)
                MyBase.New(grid)
                parentGrid = grid
            End Sub

            Public Overrides Function ProvideCommandsForKey(key As Key) As IEnumerable(Of ICommand)
                Dim commandsToExecute As List(Of ICommand) = MyBase.ProvideCommandsForKey(key).ToList()

                If key = Key.Enter Then
                    commandsToExecute.Clear()
                    commandsToExecute.Add(RadGridViewCommands.CommitEdit)
                    commandsToExecute.Add(RadGridViewCommands.MoveNext)
                    commandsToExecute.Add(RadGridViewCommands.BeginEdit)
                End If

                Return commandsToExecute
            End Function
        End Class
        ' << radgridview-commands-keyboardcommandprovider-block_1-vb


    End Class
End Namespace
