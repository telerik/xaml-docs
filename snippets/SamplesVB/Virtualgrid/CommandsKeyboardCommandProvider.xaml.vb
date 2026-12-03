Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows.Input
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class CommandsKeyboardCommandProvider
        Inherits Window
        Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-commands-keyboard-command-provider-block_1-vb
        Public Class CustomKeyboardCommandProvider
            Inherits DefaultKeyboardCommandProvider
            Private dataControl As RadVirtualGrid

            Public Sub New(dataControl As RadVirtualGrid)
                MyBase.New(dataControl)
                Me.dataControl = dataControl
            End Sub

            Public Overrides Function ProvideCommandsForKey(key As Key) As IEnumerable(Of ICommand)
                Dim commandsToExecute As List(Of ICommand) = MyBase.ProvideCommandsForKey(key).ToList()

                If key = Key.Right Then
                    commandsToExecute.Clear()
                    commandsToExecute.Add(RadVirtualGridCommands.MoveNext)
                    commandsToExecute.Add(RadVirtualGridCommands.BeginEdit)
                End If

                Return commandsToExecute
            End Function
        End Class
        ' << radvirtualgrid-commands-keyboard-command-provider-block_1-vb

        Private Sub Block2()
            ' >> radvirtualgrid-commands-keyboard-command-provider-block_2-vb
            VirtualGrid.KeyboardCommandProvider = New CustomKeyboardCommandProvider(VirtualGrid)
            ' << radvirtualgrid-commands-keyboard-command-provider-block_2-vb
        End Sub

    End Class
End Namespace
