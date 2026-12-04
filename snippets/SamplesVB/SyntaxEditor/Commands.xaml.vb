Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.SyntaxEditor.Commands

Namespace WpfApplication.SamplesCS.SyntaxEditor
    Public Partial Class Commands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radsyntaxeditor-commands-block_1-vb
            Me.syntaxEditor.Commands.NavigateNextMatchCommand.Execute("Telerik")
            Me.syntaxEditor.Commands.DeleteCommand.Execute(Nothing)
            ' << radsyntaxeditor-commands-block_1-vb

            ' >> radsyntaxeditor-commands-block_4-vb
            Dim codeCompletionCommand = CType(Me.syntaxEditor.Commands.CodeCompletionCommand, SyntaxEditorDelegateCommand)
            Me.syntaxEditor.KeyBindings.RegisterCommand(codeCompletionCommand, Key.Enter, ModifierKeys.Control)
            ' << radsyntaxeditor-commands-block_4-vb
        End Sub
    End Class
    Friend Class Test
        Private syntaxEditor As RadSyntaxEditor
        Private Sub CommandRegister()
            ' >> radsyntaxeditor-commands-block_6-vb
            Dim codeCompletionCommand = CType(syntaxEditor.Commands.CodeCompletionCommand, SyntaxEditorDelegateCommand)
            syntaxEditor.KeyBindings.UnregisterCommand(codeCompletionCommand)
            ' << radsyntaxeditor-commands-block_6-vb
        End Sub

    End Class
End Namespace
