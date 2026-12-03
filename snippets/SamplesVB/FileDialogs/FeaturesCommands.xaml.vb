Imports Telerik.Windows.Controls.FileDialogs
Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class FeaturesCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Example1Method()
            ' >> radfiledialogs-features-commands-example_1_executing_a_command_in_code-vb
            Dim command = CType(FileDialogsCommands.Delete, RoutedUICommand)
            command.Execute(Me.explorerControl, Me.explorerControl)
            ' << radfiledialogs-features-commands-example_1_executing_a_command_in_code-vb
        End Sub

        ' >> radfiledialogs-features-commands-example_3_canceling_delete_command_in_explorercontrol-vb
        Private Sub ExplorerControl_PreviewKeyDown(sender As Object, args As KeyEventArgs)
            If args.Key = Key.Delete Then
                args.Handled = True
            End If
        End Sub
        ' << radfiledialogs-features-commands-example_3_canceling_delete_command_in_explorercontrol-vb
    End Class
End Namespace
