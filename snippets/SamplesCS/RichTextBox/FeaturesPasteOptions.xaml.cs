using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesPasteOptions : Window
    {
        public FeaturesPasteOptions()
        {
            this.InitializeComponent();
        }

        private void PasteWithMergeFormatting()
        {
// >> radrichtextbox-features-paste-options-block_2-cs
    this.radRichTextBox.Paste(PasteOption.MergeFormatting);
// << radrichtextbox-features-paste-options-block_2-cs
        }

    }
}