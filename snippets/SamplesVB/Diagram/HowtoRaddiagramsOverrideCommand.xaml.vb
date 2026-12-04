Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls.Diagrams
Imports System.Linq
Imports Telerik.Windows.Diagrams.Core

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoRaddiagramsOverrideCommand
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-howto-raddiagrams-override-command-example_1_defining_commandbinding-vb
        Private Shared Sub MainPage()
            Dim commandBinding = New CommandBinding(DiagramCommands.Delete, AddressOf OnDiagramDeleteCommandExecute, AddressOf OnDiagramDeleteCommandCanExecute)
            CommandManager.RegisterClassCommandBinding(GetType(RadDiagram), commandBinding)
        End Sub
        ' << raddiagram-howto-raddiagrams-override-command-example_1_defining_commandbinding-vb

        ' >> raddiagram-howto-raddiagrams-override-command-example_2_implementing_oncanexecute-vb
        Private Shared Sub OnDiagramDeleteCommandCanExecute(sender As Object, e As CanExecuteRoutedEventArgs)
            ' Here you can implement additional logic that decides whether the command should be executed or not
            e.CanExecute = True
            e.Handled = True
        End Sub
        ' << raddiagram-howto-raddiagrams-override-command-example_2_implementing_oncanexecute-vb

        ' >> raddiagram-howto-raddiagrams-override-command-example_3_implementing_onexecute-vb
        Private Shared Sub OnDiagramDeleteCommandExecute(sender As Object, e As ExecutedRoutedEventArgs)
            Dim diagram = CType(sender, RadDiagram)
            While diagram.SelectedItems.Count() > 0
                Dim item = diagram.SelectedItems.ElementAt(diagram.SelectedItems.Count() - 1)
                If TypeOf item Is RadDiagramContainerShape Then
                    RemoveContainerShapeChildren(diagram, CType(item, RadDiagramContainerShape))
                End If
                diagram.Items.Remove(item)
            End While
        End Sub

        Private Shared Sub RemoveContainerShapeChildren(diagram As RadDiagram, container As RadDiagramContainerShape)
            While container.Items.Count > 0
                diagram.Items.Remove(container.Items(container.Items.Count - 1))
            End While
        End Sub
        ' << raddiagram-howto-raddiagrams-override-command-example_3_implementing_onexecute-vb

        ' >> raddiagram-howto-raddiagrams-override-command-example_4_implementing_command_execute_handler-vb
        Private Sub RadDiagram_CommandExecuted(sender As Object, e As CommandRoutedEventArgs)
            If e.ExecuteAction = ExecuteAction.Execute AndAlso Equals(e.Command.Name, "Cut Items") Then
                ' Execute any additional logic when the Cut action is performed. For example, show a message that tells the shape is added to the clipboard.
            End If
        End Sub
        ' << raddiagram-howto-raddiagrams-override-command-example_4_implementing_command_execute_handler-vb
    End Class
End Namespace
