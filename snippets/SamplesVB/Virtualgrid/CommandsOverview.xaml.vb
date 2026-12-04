Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class CommandsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class ButtonClickExample1
            Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

            ' >> radvirtualgrid-commands-overview-block_1-vb
            Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
                Dim moveDownCommand = TryCast(RadVirtualGridCommands.MoveDown, RoutedUICommand)
                Dim selectCommand = TryCast(RadVirtualGridCommands.SelectCurrentUnit, RoutedUICommand)
                Dim deleteCommand = TryCast(RadVirtualGridCommands.Delete, RoutedUICommand)
                moveDownCommand.Execute(Nothing, VirtualGrid)
                selectCommand.Execute(Nothing, VirtualGrid)
                deleteCommand.Execute(Nothing, VirtualGrid)
            End Sub
            ' << radvirtualgrid-commands-overview-block_1-vb
        End Class

        Private Class ButtonClickExample2
            Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

            ' >> radvirtualgrid-commands-overview-block_2-vb
            Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
                VirtualGrid.PendingCommands.Add(RadVirtualGridCommands.MoveDown)
                VirtualGrid.PendingCommands.Add(RadVirtualGridCommands.SelectCurrentUnit)
                VirtualGrid.PendingCommands.Add(RadVirtualGridCommands.Delete)
                VirtualGrid.ExecutePendingCommand()
            End Sub
            ' << radvirtualgrid-commands-overview-block_2-vb
        End Class

    End Class
End Namespace
