using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class GettingStartedFeaturesLayoutModes : Window
    {
        public GettingStartedFeaturesLayoutModes()
        {
            this.InitializeComponent();
        }

        private void SetLayoutMode()
        {
// >> radrichtextbox-getting-started-features-layout-modes-block_2-cs
	this.radRichTextBox.LayoutMode = DocumentLayoutMode.Paged;
// << radrichtextbox-getting-started-features-layout-modes-block_2-cs
        }

    }
}