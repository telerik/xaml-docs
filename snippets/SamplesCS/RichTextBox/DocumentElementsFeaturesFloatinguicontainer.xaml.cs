using Telerik.Windows.Controls;
using System.Windows;

using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsFeaturesFloatinguicontainer : Window
    {
        public DocumentElementsFeaturesFloatinguicontainer()
        {
            this.InitializeComponent();
        }

        private void InsertFloatingContainer()
        {
        // >> radrichtextbox-document-elements-features-floatinguicontainer-block_1-cs
        RadButton radButton = new RadButton()
        {
            Content = "Hello",
            Width = 200,
            Height = 40
        };

        FloatingUIContainer floatingContainer = new FloatingUIContainer(radButton, new Size(radButton.Width, radButton.Height));

        radRichTextBox.InsertInline(floatingContainer);
// << radrichtextbox-document-elements-features-floatinguicontainer-block_1-cs
        }


        private RadRichTextBox radRichTextBox = new RadRichTextBox();

    }
}