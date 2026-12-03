using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.RichTextBoxCommands;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesCommands : Window
    {
        public FeaturesCommands()
        {
            this.InitializeComponent();
        }

        private sealed class CommandsSample : FeaturesCommands
        {
            // >> radrichtextbox-features-commands-block_2-cs

            public CommandsSample()
            {
                InitializeComponent();
                this.radRichTextBox.Commands.ToggleBoldCommand.ToggleStateChanged += this.ToggleBoldCommand_ToggleStateChanged;
            }
            public void ToggleBoldCommand_ToggleStateChanged(object sender, StylePropertyChangedEventArgs<bool> e)
            {
                this.BoldButton.IsChecked = e.NewValue;
            }
            // << radrichtextbox-features-commands-block_2-cs
        }

        private void UnregisterSaveCommand()
        {
            // >> radrichtextbox-features-commands-block_5-cs

            this.radRichTextBox.RegisteredApplicationCommands.Remove(ApplicationCommands.Save);
            // << radrichtextbox-features-commands-block_5-cs
        }

        private void RegisterSaveCommand()
        {
            // >> radrichtextbox-features-commands-block_7-cs

            this.radRichTextBox.RegisteredApplicationCommands.Add(ApplicationCommands.Save);
            // << radrichtextbox-features-commands-block_7-cs
        }

        private void SuppressSaveShortcut()
        {
            // >> radrichtextbox-features-commands-block_9-cs

            this.radRichTextBox.PreviewEditorKeyDown += (sender, e) =>
                {
                    if (Keyboard.IsKeyDown(Key.LeftCtrl) && e.Key == Key.S)
                    {
                        e.SuppressDefaultAction = true;
                    }
                };
            // << radrichtextbox-features-commands-block_9-cs
        }

        private void RegisterCommandEvents()
        {
            // >> radrichtextbox-features-commands-block_11-cs

            this.radRichTextBox.CommandExecuting += RadRichTextBox_CommandExecuting;
            this.radRichTextBox.CommandExecuted += RadRichTextBox_CommandExecuted;
            this.radRichTextBox.CommandError += RadRichTextBox_CommandError;
            // << radrichtextbox-features-commands-block_11-cs
        }

        private void RadRichTextBox_CommandExecuting(object sender, CommandExecutingEventArgs e)
        {
            this.radRichTextBox_CommandExecuting(sender, e);
        }

        // >> radrichtextbox-features-commands-block_13-cs

        void radRichTextBox_CommandExecuting(object sender, Telerik.Windows.Documents.RichTextBoxCommands.CommandExecutingEventArgs e)
        {
            if (e.Command is PasteCommand)
            {
                // Process the text
            }
        }
        // << radrichtextbox-features-commands-block_13-cs

        // >> radrichtextbox-features-commands-block_15-cs

        void radRichTextBox_CommandExecuting1(object sender, Telerik.Windows.Documents.RichTextBoxCommands.CommandExecutingEventArgs e)
        {
            if (e.Command is PasteCommand)
            {
                e.Cancel = true;
            }
        }
        // << radrichtextbox-features-commands-block_15-cs

        // >> radrichtextbox-features-commands-block_17-cs

        private void RadRichTextBox_CommandExecuted(object sender, CommandExecutedEventArgs e)
        {
            if (e.Command is InsertPictureCommand)
            {
                // After inserting an image, ensure that its width is not more than 200px.
                double maxWidth = 200;

                foreach (var image in this.radRichTextBox.Document.EnumerateChildrenOfType<ImageInline>())
                {
                    double ratio = image.Height / image.Width;
                    this.radRichTextBox.ChangeImageSize(image, new Size(maxWidth, maxWidth * ratio));
                }
            }
        }
        // << radrichtextbox-features-commands-block_17-cs

        // >> radrichtextbox-features-commands-block_19-cs

        private void RadRichTextBox_CommandError(object sender, CommandErrorEventArgs e)
        {
            // Log the error 
            e.Handled = true;
        }
        // << radrichtextbox-features-commands-block_19-cs

    }
}