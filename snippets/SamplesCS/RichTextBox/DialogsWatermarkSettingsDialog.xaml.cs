using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DialogsWatermarkSettingsDialog : Window
    {
        public DialogsWatermarkSettingsDialog()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox richTextBox = new RadRichTextBox();

        private void ShowDialogExamples()
        {
            // >> radrichtextbox-dialogs-watermark-settings-dialog-block_1-cs
            this.richTextBox.Commands.ShowWatermarkSettingsDialogCommand.Execute(null);
            // << radrichtextbox-dialogs-watermark-settings-dialog-block_1-cs

            // >> radrichtextbox-dialogs-watermark-settings-dialog-block_2-cs
            this.richTextBox.ShowWatermarkSettingsDialog();
            // << radrichtextbox-dialogs-watermark-settings-dialog-block_2-cs
        }

    }
}