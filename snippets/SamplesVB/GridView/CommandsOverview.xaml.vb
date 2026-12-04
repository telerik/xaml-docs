Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class CommandsOverview
        Inherits Window
        Private clubsGrid As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-commands-overview-example_5_initializing_raddiagramcommands-vb      
            Dim deleteCommand = RadGridViewCommands.Delete
            Dim beginInsertCommand = RadGridViewCommands.BeginInsert
            Dim cancelRowEditCommand = RadGridViewCommands.CancelRowEdit
            Dim commitEditCommand = RadGridViewCommands.CommitEdit
            ' << radgridview-commands-overview-example_5_initializing_raddiagramcommands-vb
        End Sub

        ' >> radgridview-commands-overview-example_1_executing_different_commands-vb
        Private Sub Button1_Click(sender As Object, e As RoutedEventArgs)
            Dim moveDownCommand = TryCast(RadGridViewCommands.MoveDown, RoutedUICommand)
            Dim selectCommand = TryCast(RadGridViewCommands.SelectCurrentUnit, RoutedUICommand)
            Dim deleteCommand = TryCast(RadGridViewCommands.Delete, RoutedUICommand)
            moveDownCommand.Execute(Nothing, clubsGrid)
            selectCommand.Execute(Nothing, clubsGrid)
            deleteCommand.Execute(Nothing, clubsGrid)
        End Sub
        ' << radgridview-commands-overview-example_1_executing_different_commands-vb

        ' >> radgridview-commands-overview-example_2_executing_different_commands_with_the_executependingcommand_method-vb
        Private Sub Button2_Click(sender As Object, e As RoutedEventArgs)
            clubsGrid.PendingCommands.Add(RadGridViewCommands.MoveDown)
            clubsGrid.PendingCommands.Add(RadGridViewCommands.SelectCurrentUnit)
            clubsGrid.PendingCommands.Add(RadGridViewCommands.Delete)
            clubsGrid.ExecutePendingCommand()
        End Sub
        ' << radgridview-commands-overview-example_2_executing_different_commands_with_the_executependingcommand_method-vb        
    End Class
End Namespace
