using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesNonBreakingSpaces : Window
    {
        public FeaturesNonBreakingSpaces()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void InsertNonBreakingSpace()
        {
// >> radrichtextbox-features-non-breaking-spaces-block_1-cs

    this.radRichTextBox.InsertNonBreakingSpace();
// << radrichtextbox-features-non-breaking-spaces-block_1-cs
        }

    }
}