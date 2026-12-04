using Telerik.Windows.Controls;
using System.Windows;
using System;

using System.IO;
using Microsoft.Win32;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsFeaturesInlineimage : Window
    {
        public DocumentElementsFeaturesInlineimage()
        {
            this.InitializeComponent();
        }

        private void CreateDocumentWithImage()
        {
        // >> radrichtextbox-document-elements-features-inlineimage-block_2-cs
        Section section = new Section();
        Paragraph paragraph = new Paragraph();
        Stream stream = Application.GetResourceStream(new Uri(@"/Help.RadRichTextBoxSamples;component/Demos/Images/RadRichTextBox.png", UriKind.RelativeOrAbsolute)).Stream;
        Size size = new Size(236, 50);
        ImageInline image = new ImageInline(stream, size, "png");
        paragraph.Inlines.Add(image);
	section.Children.Add(paragraph);
	this.radRichTextBox.Document.Sections.Add(section);
// << radrichtextbox-document-elements-features-inlineimage-block_2-cs
        }


// >> radrichtextbox-document-elements-features-inlineimage-block_5-cs

    private void ImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Images|*.jpg;*.png";
            openDialog.Multiselect = false;
            bool? dialogResult = openDialog.ShowDialog();
            if (dialogResult == true)
            {
                Stream stream = openDialog.OpenFile();
                string extension = Path.GetExtension(openDialog.FileName);
                this.radRichTextBox.InsertImage(stream, extension);
            }
        }
        // << radrichtextbox-document-elements-features-inlineimage-block_5-cs

    }
}