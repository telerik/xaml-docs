using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SyntaxEditor.UI;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesKeyboardSupport : Window
    {
        public FeaturesKeyboardSupport()
        {
            this.InitializeComponent();
        }
        // >> radsyntaxeditor-features-keyboard-support-block_1-cs
        private void SyntaxEditor_PreviewSyntaxEditorKeyDown(object sender, PreviewSyntaxEditorKeyEventArgs e)
        {
            if (e.Key == Key.S && KeyboardModifiers.IsControlDown)
            {
                e.OriginalArgs.Handled = true;
            }
        }
        // << radsyntaxeditor-features-keyboard-support-block_1-cs
    }
}

