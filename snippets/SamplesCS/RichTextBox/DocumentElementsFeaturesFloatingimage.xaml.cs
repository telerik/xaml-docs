using Telerik.Windows.Controls;
using System.Windows;
using System;

using System.IO;
using Telerik.Windows.Documents.Model;

using Telerik.Windows.Documents.Model.FloatingBlocks;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsFeaturesFloatingimage : Window
    {
        public DocumentElementsFeaturesFloatingimage()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-document-elements-features-floatingimage-block_2-cs

        private FloatingImageBlock CreateFloatingImageBlock()
        {
            Stream stream = Application.GetResourceStream(new Uri(@"/Help.RadRichTextBoxSamples;component/Demos/Images/RadRichTextBox.png", UriKind.RelativeOrAbsolute)).Stream;
            Size size = new Size(236, 50);
            ImageInline image = new ImageInline(stream, size, "png");

            FloatingImageBlock floatingBlock = new FloatingImageBlock();
            floatingBlock.ImageInline = image;
            floatingBlock.HorizontalPosition = new FloatingBlockHorizontalPosition(HorizontalRelativeFrom.Paragraph, 120);

            return floatingBlock;
        }
        // << radrichtextbox-document-elements-features-floatingimage-block_2-cs

        private void CreateDocumentWithFloatingImage()
        {
            // >> radrichtextbox-document-elements-features-floatingimage-block_4-cs

            Section section = new Section();
            Paragraph paragraph = new Paragraph();
            paragraph.Inlines.Add(this.CreateFloatingImageBlock());
            section.Children.Add(paragraph);

            RadDocument document = new RadDocument();
            document.Sections.Add(section);
            this.radRichTextBox.Document = document;
            // << radrichtextbox-document-elements-features-floatingimage-block_4-cs
        }

        private void InsertFloatingImage()
        {
            // >> radrichtextbox-document-elements-features-floatingimage-block_6-cs

            FloatingImageBlock floatingBlock = this.CreateFloatingImageBlock();
            this.radRichTextBox.InsertInline(floatingBlock);
            // << radrichtextbox-document-elements-features-floatingimage-block_6-cs
        }
    }
}