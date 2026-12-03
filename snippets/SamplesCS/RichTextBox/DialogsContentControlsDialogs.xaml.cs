using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsContentControlsDialogs : Window
    {
        private RadRichTextBox richTextBox = new RadRichTextBox();

        public DialogsContentControlsDialogs()
        {
            this.InitializeComponent();

            // >> radrichtextbox-dialogs-content-controls-dialogs-block_1-cs
            this.richTextBox.Commands.ShowContentControlPropertiesDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-content-controls-dialogs-block_1-cs
        }
    }
}