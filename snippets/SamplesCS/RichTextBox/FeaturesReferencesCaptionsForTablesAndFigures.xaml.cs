using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;
using Documents = Telerik.Windows.Documents;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesReferencesCaptionsForTablesAndFigures : Window
    {
        public FeaturesReferencesCaptionsForTablesAndFigures()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox1 = new RadRichTextBox();
        private RadRichTextBox editor => this.radRichTextBox1;

        // >> radrichtextbox-features-references-captions-for-tables-and-figures-block_1-cs
        public void InsertCaption(CaptionDefinition definition, string caption, bool includeLabel, bool insertBelow)
        // << radrichtextbox-features-references-captions-for-tables-and-figures-block_1-cs
        {
            this.radRichTextBox1.InsertCaption(definition, caption, includeLabel, insertBelow);
        }

        private void InsertCaptions()
        {
            // >> radrichtextbox-features-references-captions-for-tables-and-figures-block_2-cs
            CaptionDefinition captionDefinition = new CaptionDefinition();
            captionDefinition.Label = "testLabel";
            captionDefinition.NumberingFormat = Documents.Model.Fields.NumberingFormat.Arabic;
            captionDefinition.SeparatorType = Documents.Model.Fields.CaptionSeparatorType.Colon;
            this.radRichTextBox1.InsertCaption(captionDefinition, "captionText", true, true);
            // << radrichtextbox-features-references-captions-for-tables-and-figures-block_2-cs

            // >> radrichtextbox-features-references-captions-for-tables-and-figures-block_3-cs
            this.radRichTextBox1.InsertCaption(this.editor.Document.CaptionDefinitions["Table"], "captionText", true, true);
            // << radrichtextbox-features-references-captions-for-tables-and-figures-block_3-cs
        }

    }
}