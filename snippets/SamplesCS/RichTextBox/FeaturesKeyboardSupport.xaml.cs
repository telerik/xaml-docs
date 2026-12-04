using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesKeyboardSupport : Window
    {
        public FeaturesKeyboardSupport()
        {
            this.InitializeComponent();

            // >> radrichtextbox-features-keyboard-support-block_4-cs
            this.radRichTextBox.RegisteredApplicationCommands.Remove(System.Windows.Input.ApplicationCommands.New);
            // << radrichtextbox-features-keyboard-support-block_4-cs

            // >> radrichtextbox-features-keyboard-support-block_7-cs

            this.radRichTextBox.PreviewEditorKeyDown += (sender, args) =>
            {
                if (Keyboard.Modifiers.HasFlag(ModifierKeys.Alt) && Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && args.Key == Key.E)
                {
                    args.SuppressDefaultAction = true;
                    args.OriginalArgs.Handled = true;
                    this.radRichTextBox.Insert("€");
                }
            };
            // << radrichtextbox-features-keyboard-support-block_7-cs
        }
    }
}