using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Telerik.Windows.Documents.Layout;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.UI;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesDocumentElementsHyperlink : Window
    {
        public FeaturesDocumentElementsHyperlink()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void InsertExternalHyperlink()
        {
        // >> radrichtextbox-features-document-elements-hyperlink-block_1-cs
        HyperlinkInfo info = new HyperlinkInfo()
        {
            NavigateUri = "https://www.telerik.com/products/wpf/overview.aspx",
            Target = HyperlinkTargets.Blank,
            IsAnchor = false,
            ToolTip = "Telerik UI for WPF website"
        };
	this.radRichTextBox.InsertHyperlink(info, "RichTextBox demo");
// << radrichtextbox-features-document-elements-hyperlink-block_1-cs
        }

        private void InsertBookmarkHyperlink()
        {
// >> radrichtextbox-features-document-elements-hyperlink-block_2-cs
	HyperlinkInfo info = new HyperlinkInfo()
    {
        NavigateUri = "bookmark1",
        Target = HyperlinkTargets.Self,
        IsAnchor = true
    };
	this.radRichTextBox.InsertHyperlink(info, "Link to Bookmark 1");
// << radrichtextbox-features-document-elements-hyperlink-block_2-cs
        }

        private void RemoveHyperlink()
        {
// >> radrichtextbox-features-document-elements-hyperlink-block_3-cs
	this.radRichTextBox.RemoveHyperlink();
// << radrichtextbox-features-document-elements-hyperlink-block_3-cs
        }

        private void CreateHyperlinkRange()
        {
// >> radrichtextbox-features-document-elements-hyperlink-block_4-cs
	// creating the hyperlink range	
	HyperlinkRangeStart hyperlinkStart = new HyperlinkRangeStart();
        HyperlinkRangeEnd hyperlinkEnd = new HyperlinkRangeEnd();
        hyperlinkEnd.PairWithStart(hyperlinkStart);
	HyperlinkInfo hyperlinkInfo = new HyperlinkInfo() { NavigateUri = "http://telerik.com", Target = HyperlinkTargets.Blank };
        hyperlinkStart.HyperlinkInfo = hyperlinkInfo;
	
	// document setup
	RadDocument document = new RadDocument();
        Section section = new Section();
        Paragraph paragraph = new Paragraph();
        Span spanBefore = new Span("Text before the image ");
        ImageInline image = new ImageInline(new Uri("/Telerik.Windows.Controls.RichTextBoxUI;component/Images/MSOffice/32/Picture.png", UriKind.Relative));
        image.Size = new Size(32, 32);
        Span spanAfter = new Span(" and some text after the image");

        // inserting the hyper link range and the content where the hyper links spans
        paragraph.Inlines.Add(hyperlinkStart);
	paragraph.Inlines.Add(spanBefore);
	paragraph.Inlines.Add(image);
	paragraph.Inlines.Add(spanAfter);
	section.Blocks.Add(paragraph);
	Paragraph anotherParagraph = new Paragraph();
        anotherParagraph.Inlines.Add(new Span("Another paragraph here and still in hyperlink"));
	anotherParagraph.Inlines.Add(hyperlinkEnd);
	
	section.Blocks.Add(anotherParagraph);
	document.Sections.Add(section);	
	this.radRichTextBox.Document = document;
// << radrichtextbox-features-document-elements-hyperlink-block_4-cs
        }

        private void ReplaceHyperlinks()
        {
// >> radrichtextbox-features-document-elements-hyperlink-block_5-cs
	IEnumerable<HyperlinkRangeStart> links = this.radRichTextBox.Document.EnumerateChildrenOfType<HyperlinkRangeStart>();
	foreach (HyperlinkRangeStart link in links)
	{
	    this.radRichTextBox.Document.CaretPosition.MoveToInline(link.FirstLayoutBox as InlineLayoutBox, 0);
	    this.radRichTextBox.Document.Selection.SelectAnnotationRange(link);
	    this.radRichTextBox.Delete(false);
	    this.radRichTextBox.Insert("Removed hyperlink");
	}
// << radrichtextbox-features-document-elements-hyperlink-block_5-cs
        }

        // This region contains XAML rather than executable C#.
        private const string HyperlinkToolTipMarkup = """
// >> radrichtextbox-features-document-elements-hyperlink-block_6-cs
	<telerik:RadRichTextBox HyperlinkToolTipFormatString = "{}Navigate to '{0}' by pressing {1}" />
// << radrichtextbox-features-document-elements-hyperlink-block_6-cs
""";

        private void InsertHyperlinkWithToolTip()
        {
// >> radrichtextbox-features-document-elements-hyperlink-block_7-cs
HyperlinkInfo info = new HyperlinkInfo()
    {
        NavigateUri = "https://www.telerik.com/products/wpf/overview.aspx",
	Target = HyperlinkTargets.Blank,
	IsAnchor = false,
	ToolTip = "Telerik UI for WPF product page. Use Ctrl+Click to open the page."
};
this.radRichTextBox.InsertHyperlink(info, "UI for WPF");
// << radrichtextbox-features-document-elements-hyperlink-block_7-cs
        }

    // >> radrichtextbox-features-document-elements-hyperlink-block_8-cs
 private void RadRichTextBox_HyperlinkToolTipShowing(object sender, Telerik.Windows.Documents.UI.HyperlinkToolTipShowingEventArgs e)
    {
        HyperlinkRangeStart hyperlinkAnnotationRangeStart = e.HyperlinkAnnotationMarker;
        HyperlinkInfo hyperlinkInfo = hyperlinkAnnotationRangeStart.HyperlinkInfo;
        string originalToolTip = e.ToolTip;

        e.ToolTip = "New tooltip value";

        // set e.Cancel = true; to cancel the tooltip showing
    }
// << radrichtextbox-features-document-elements-hyperlink-block_8-cs

        private void EnableSingleClickNavigation()
        {
    // >> radrichtextbox-features-document-elements-hyperlink-block_9-cs
    this.radRichTextBox.HyperlinkNavigationMode = Telerik.Windows.Documents.UI.HyperlinkNavigationMode.Click;
// << radrichtextbox-features-document-elements-hyperlink-block_9-cs
        }

    // >> radrichtextbox-features-document-elements-hyperlink-block_10-cs
    private void RadRichTextBox_HyperlinkClicked(object sender, HyperlinkClickedEventArgs e)
    {
        var link = e.URL;
        if (link.EndsWith("exe"))
        {
            e.Handled = true;
            MessageBoxResult Result = MessageBox.Show("You are about to open an executable file. Do you want to proceed", "Possible unsafe link", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (Result == MessageBoxResult.Yes)
            {
                Process.Start(new ProcessStartInfo()
                {
                    FileName = link,
                    UseShellExecute = true
                });
            }
        }
    }
    // << radrichtextbox-features-document-elements-hyperlink-block_10-cs

}
}