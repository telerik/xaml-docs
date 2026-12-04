using Telerik.Windows.Controls;
using System.Windows;

using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Layout;

using Telerik.Windows.Documents;
using Telerik.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsFeaturesSection : Window
    {
        public DocumentElementsFeaturesSection()
        {
            this.InitializeComponent();
        }

        private void ConfigureSection()
        {
            RadDocument radDocument = new RadDocument();
        // >> radrichtextbox-document-elements-features-section-block_1-cs
        Section section = new Section();
	this.radRichTextBox.Document.Sections.Add(section);
// << radrichtextbox-document-elements-features-section-block_1-cs

// >> radrichtextbox-document-elements-features-section-block_2-cs
	this.radRichTextBox.InsertSectionBreak(SectionBreakType.NextPage);
// << radrichtextbox-document-elements-features-section-block_2-cs

// >> radrichtextbox-document-elements-features-section-block_3-cs
		//When creating a Section programmatically
		section.PageMargin = new Padding(40, 40, 30, 30);
		
		//When the section has already been added to the document
		this.editor.ChangeSectionPageMargin(new Padding(40, 40, 30, 30));
// << radrichtextbox-document-elements-features-section-block_3-cs

// >> radrichtextbox-document-elements-features-section-block_4-cs
		//When creating a Section programmatically
		section.PageOrientation = PageOrientation.Landscape;
		
		//When the section has already been added to the document
		this.editor.ChangeSectionPageOrientation(PageOrientation.Landscape);
// << radrichtextbox-document-elements-features-section-block_4-cs

// >> radrichtextbox-document-elements-features-section-block_5-cs
		//When creating a Section programmatically
		section.PageSize = PaperTypeConverter.ToSize(PaperTypes.A4);
		
		//When the section has already been added to the document
		this.editor.ChangeSectionPageSize(PaperTypeConverter.ToSize(PaperTypes.A4));
// << radrichtextbox-document-elements-features-section-block_5-cs

// >> radrichtextbox-document-elements-features-section-block_6-cs
	Header header = new Header() { Body = radDocument, IsLinkedToPrevious = false };
        // << radrichtextbox-document-elements-features-section-block_6-cs

        // >> radrichtextbox-document-elements-features-section-block_7-cs
        section.Headers.First = header;
// << radrichtextbox-document-elements-features-section-block_7-cs

// >> radrichtextbox-document-elements-features-section-block_8-cs

	this.editor.UpdateHeader(this.editor.Document.Sections.First, HeaderFooterType.First, header);
        // << radrichtextbox-document-elements-features-section-block_8-cs
        }


        private void CreateSectionWithParagraph()
        {
        // >> radrichtextbox-document-elements-features-section-block_9-cs
        Section section = new Section();
        Paragraph paragraph = new Paragraph();
        section.Blocks.Add(paragraph);
// << radrichtextbox-document-elements-features-section-block_9-cs
        }


        private void InsertParagraph()
        {
// >> radrichtextbox-document-elements-features-section-block_10-cs
	this.radRichTextBox.InsertParagraph();
// << radrichtextbox-document-elements-features-section-block_10-cs
        }


        private RadRichTextBox radRichTextBox = new RadRichTextBox();
        private RadRichTextBox editor => this.radRichTextBox;

    }
}