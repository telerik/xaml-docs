using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Controls.Primitives;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class GettingStartedFormattingViaASampleUi : Window
    {
        public GettingStartedFormattingViaASampleUi()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        // >> radrichtextbox-getting-started-formatting-via-a-sample-ui-block_2-cs
        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            this.radRichTextBox.ToggleBold();
            this.radRichTextBox.Focus(); //return focus to the control
        }
        private void ItalicButton_Click(object sender, RoutedEventArgs e)
        {
            this.radRichTextBox.ToggleItalic();
            this.radRichTextBox.Focus(); //return focus to the control
        }
        private void UnderlineButton_Click(object sender, RoutedEventArgs e)
        {
            this.radRichTextBox.ToggleUnderline();
            this.radRichTextBox.Focus(); //return focus to the control
        }
        // << radrichtextbox-getting-started-formatting-via-a-sample-ui-block_2-cs

        private void SubscribeToToggleChanges()
        {
            // >> radrichtextbox-getting-started-formatting-via-a-sample-ui-block_4-cs

            InitializeComponent();
            this.radRichTextBox.Commands.ToggleBoldCommand.ToggleStateChanged += new EventHandler<Telerik.Windows.Documents.RichTextBoxCommands.StylePropertyChangedEventArgs<bool>>(ToggleCommand_ToggleStateChanged);
            this.radRichTextBox.Commands.ToggleItalicCommand.ToggleStateChanged += new EventHandler<Telerik.Windows.Documents.RichTextBoxCommands.StylePropertyChangedEventArgs<bool>>(ToggleCommand_ToggleStateChanged);
            this.radRichTextBox.Commands.ToggleUnderlineCommand.ToggleStateChanged += new EventHandler<Telerik.Windows.Documents.RichTextBoxCommands.StylePropertyChangedEventArgs<bool>>(ToggleCommand_ToggleStateChanged);
        }

        void ToggleCommand_ToggleStateChanged(object sender, Telerik.Windows.Documents.RichTextBoxCommands.StylePropertyChangedEventArgs<bool> e)
        {
            ToggleButton button = sender as ToggleButton;
            if (button != null)
            {
                button.IsChecked = e.NewValue;
            }
        }
        // << radrichtextbox-getting-started-formatting-via-a-sample-ui-block_4-cs

    }
}