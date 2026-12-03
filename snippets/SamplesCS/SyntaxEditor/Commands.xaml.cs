using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SyntaxEditor.Commands;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class Commands : Window
    {
        public Commands()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-commands-block_1-cs
            this.syntaxEditor.Commands.NavigateNextMatchCommand.Execute("Telerik");
            this.syntaxEditor.Commands.DeleteCommand.Execute(null);
            // << radsyntaxeditor-commands-block_1-cs

            // >> radsyntaxeditor-commands-block_3-cs
            SyntaxEditorDelegateCommand codeCompletionCommand = (SyntaxEditorDelegateCommand)this.syntaxEditor.Commands.CodeCompletionCommand;
            this.syntaxEditor.KeyBindings.RegisterCommand(codeCompletionCommand, Key.Enter, ModifierKeys.Control);
            // << radsyntaxeditor-commands-block_3-cs
        }
    }
    class Test
    {
        RadSyntaxEditor syntaxEditor;
        void CommandRegister()
        {
            // >> radsyntaxeditor-commands-block_5-cs
            SyntaxEditorDelegateCommand codeCompletionCommand = (SyntaxEditorDelegateCommand)this.syntaxEditor.Commands.CodeCompletionCommand;
            this.syntaxEditor.KeyBindings.UnregisterCommand(codeCompletionCommand);
            // << radsyntaxeditor-commands-block_5-cs
        }

    }
}