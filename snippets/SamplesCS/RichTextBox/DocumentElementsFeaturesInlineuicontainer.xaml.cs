using Telerik.Windows.Controls;
using System.Windows;

using System.IO;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Xml;
using Microsoft.Win32;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsFeaturesInlineuicontainer : Window
    {
        public DocumentElementsFeaturesInlineuicontainer()
        {
            this.InitializeComponent();
        }

        private void InsertInlineContainer()
        {
            // >> radrichtextbox-document-elements-features-inlineuicontainer-block_2-cs
            Section section = new Section();
            Paragraph paragraph = new Paragraph();
            InlineUIContainer container = new InlineUIContainer();
            container.UiElement = new Button();
            container.Height = 25;
            container.Width = 70;
            paragraph.Inlines.Add(container);
            section.Blocks.Add(paragraph);
            this.radRichTextBox.Document.Sections.Add(section);
            // << radrichtextbox-document-elements-features-inlineuicontainer-block_2-cs
        }


        // >> radrichtextbox-document-elements-features-inlineuicontainer-block_4-cs
        private static Size defaultSize = new Size(900, 400);
        private void InsertMedia(Size size)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == true)
            {
                Stream stream = ofd.OpenFile();
                MediaElement media = new MediaElement();
                InlineUIContainer container = new InlineUIContainer()
                {
                    UiElement = media
                };
                if (size != Size.Empty)
                {
                    container.Height = size.Height;
                    container.Width = size.Width;
                }
                this.radRichTextBox1.InsertInline(container);
            }
        }
        private void buttonInsertVideo_Click(object sender, RoutedEventArgs e)
        {
            InsertMedia(defaultSize);
        }
        private void buttonInsertAudio_Click(object sender, RoutedEventArgs e)
        {
            InsertMedia(Size.Empty);
        }
        // << radrichtextbox-document-elements-features-inlineuicontainer-block_4-cs

        // >> radrichtextbox-document-elements-features-inlineuicontainer-block_6-cs
        public class CopyableInlineUIContainer : InlineUIContainer
        {
            internal CopyableInlineUIContainer()
            {

            }

            public CopyableInlineUIContainer(UIElement uiElement, Size size)
                : base(uiElement, size)
            {

            }

            public override bool IsCopyable
            {
                get
                {
                    return true;
                }
            }

            protected override DocumentElement CreateNewElementInstance()
            {
                return new CopyableInlineUIContainer();
            }

            protected override void CopyPropertiesFromOverride(DocumentElement fromElement)
            {
                CopyableInlineUIContainer fromUIContainer = (CopyableInlineUIContainer)fromElement;
                this.Width = fromUIContainer.Width;
                this.Height = fromUIContainer.Height;

                Button originalButton = (Button)fromUIContainer.UiElement;
                this.UiElement = new Button()
                {
                    Width = originalButton.Width,
                    Height = originalButton.Height,
                    Content = originalButton.Content.ToString()
                };
            }
        }
        // << radrichtextbox-document-elements-features-inlineuicontainer-block_6-cs

    }

    public static class InlineUIElementExtensions
    {
        // >> radrichtextbox-document-elements-features-inlineuicontainer-block_8-cs
        public static UIElement Clone(this UIElement elementToClone)
        {
            if (elementToClone != null)
            {
                string elementXaml = XamlWriter.Save(elementToClone);
                StringReader stringReader = new StringReader(elementXaml);

                XmlReader xmlReader = XmlTextReader.Create(stringReader, new XmlReaderSettings());
                return (UIElement)XamlReader.Load(xmlReader);
            }

            return null;
        }
        // << radrichtextbox-document-elements-features-inlineuicontainer-block_8-cs
    }

    public partial class DocumentElementsFeaturesInlineuicontainer
    {

        private RadRichTextBox radRichTextBox1 => this.radRichTextBox;

    }
}