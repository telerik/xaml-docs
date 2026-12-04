using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.RichTextBoxUI;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class UiForApplyingRichTextFormattingFeaturesSelectionMiniToolbar : Window
    {
        public UiForApplyingRichTextFormattingFeaturesSelectionMiniToolbar()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void ConfigureMiniToolbar()
        {
        // >> radrichtextbox-ui-for-applying-rich-text-formatting-features-selection-mini-toolbar-block_1-cs

        var miniToolbar = radRichTextBox.SelectionMiniToolBar as SelectionMiniToolBar;
        miniToolbar.IsTransparencyEnabled = false;

// << radrichtextbox-ui-for-applying-rich-text-formatting-features-selection-mini-toolbar-block_1-cs
        }

    }
}