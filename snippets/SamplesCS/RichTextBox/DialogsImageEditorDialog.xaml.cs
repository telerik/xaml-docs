using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsImageEditorDialog : Window
    {
        private RadRichTextBox richTextBox = new RadRichTextBox();

        public DialogsImageEditorDialog()
        {
            this.InitializeComponent();
            // >> radrichtextbox-dialogs-image-editor-dialog-block_1-cs
            this.richTextBox.Commands.ShowImageEditorCommand.Execute(null);
            // << radrichtextbox-dialogs-image-editor-dialog-block_1-cs

            // >> radrichtextbox-dialogs-image-editor-dialog-block_2-cs
            this.richTextBox.ShowImageEditorDialog();
            // << radrichtextbox-dialogs-image-editor-dialog-block_2-cs
        }
    }
}