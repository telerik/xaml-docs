using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model.LineNumberings;
using Documents = Telerik.Windows.Documents;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesLineNumbering : Window
    {
        public FeaturesLineNumbering()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void ConfigureLineNumbering()
        {
        // >> radrichtextbox-features-line-numbering-block_1-cs

        Documents.Model.LineNumberings.LineNumbering numbering = new Telerik.Windows.Documents.Model.LineNumberings.LineNumbering(
            start: 10,
            distance: 20,
            countBy: 2,
            restart: LineNumberingRestartType.Continuous); 

	this.radRichTextBox.Document.Selection.SelectAll();
	this.radRichTextBox.ChangeSectionLineNumbering(numbering);
// << radrichtextbox-features-line-numbering-block_1-cs
        }

    }
}