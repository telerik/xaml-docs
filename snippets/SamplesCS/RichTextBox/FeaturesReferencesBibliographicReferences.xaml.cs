using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.BibliographicReferences;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesReferencesBibliographicReferences : Window
    {
        public FeaturesReferencesBibliographicReferences()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox editor = new RadRichTextBox();
        private IDictionary<string, BibliographicReferenceStyleBase> BibliographicStyles => this.editor.Document.BibliographicStyles;

        private void InsertBibliographicReferences()
        {
            // >> radrichtextbox-features-references-bibliographic-references-block_1-cs
            BibliographicSource bibliographicSource = new BibliographicSource("test");
            bibliographicSource.Author = "authorTest";
            bibliographicSource.Title = "titleTest";
            bibliographicSource.Editor = "editorTest";
            bibliographicSource.SourceType = BibliographicSourceType.Book;
            this.editor.Document.BibliographicSources.Add(bibliographicSource);
            // << radrichtextbox-features-references-bibliographic-references-block_1-cs

            // >> radrichtextbox-features-references-bibliographic-references-block_2-cs
            APAFifthEditionStyle APAFifthEdition = new APAFifthEditionStyle();
            this.BibliographicStyles.Add(APAFifthEdition.Key, APAFifthEdition);

            HarvardAnglia2008Style HarvardAnglia2008 = new HarvardAnglia2008Style();
            this.BibliographicStyles.Add(HarvardAnglia2008.Key, HarvardAnglia2008);

            ISO690_FirstElementAndDateStyle ISO690_FirstElementAndDate =
            new ISO690_FirstElementAndDateStyle();
            this.BibliographicStyles.Add(ISO690_FirstElementAndDate.Key,
            ISO690_FirstElementAndDate);
            // << radrichtextbox-features-references-bibliographic-references-block_2-cs

            // >> radrichtextbox-features-references-bibliographic-references-block_3-cs
            CitationField citationField = new CitationField();
            citationField.SourceName = "test";
            this.editor.InsertField(citationField, FieldDisplayMode.Result);
            // << radrichtextbox-features-references-bibliographic-references-block_3-cs

            // >> radrichtextbox-features-references-bibliographic-references-block_4-cs
            BibliographyField bibliographyField = new BibliographyField();
            this.editor.InsertField(bibliographyField, FieldDisplayMode.Result);
            // << radrichtextbox-features-references-bibliographic-references-block_4-cs

            // >> radrichtextbox-features-references-bibliographic-references-block_5-cs
            this.editor.ChangeBibliographicStyle(new HarvardAnglia2008Style());
            // << radrichtextbox-features-references-bibliographic-references-block_5-cs
        }

    }
}