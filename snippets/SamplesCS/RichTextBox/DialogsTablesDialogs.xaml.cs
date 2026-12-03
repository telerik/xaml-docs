using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsTablesDialogs : Window
    {
        public DialogsTablesDialogs()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-tables-dialogs-block_1-cs
            this.richTextBox.Commands.ShowTablePropertiesDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-tables-dialogs-block_1-cs

            // >> radrichtextbox-dialogs-tables-dialogs-block_2-cs
            this.richTextBox.ShowInsertTableDialog();
            // << radrichtextbox-dialogs-tables-dialogs-block_2-cs
        }
    }
}