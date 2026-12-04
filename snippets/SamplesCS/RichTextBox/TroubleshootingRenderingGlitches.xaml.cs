using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.UI.TextBlocks;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class TroubleshootingRenderingGlitches : Window
    {
        public TroubleshootingRenderingGlitches()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void ConfigureTextRendering()
        {
// >> radrichtextbox-troubleshooting-rendering-glitches-block_1-cs

    this.radRichTextBox.TextRenderingMode = TextBlockRenderingMode.TextBlockWithPropertyCaching;
// << radrichtextbox-troubleshooting-rendering-glitches-block_1-cs
        }

    }
}