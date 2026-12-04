using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsTableRepeatTableHeaderRow : Window
    {
        public DocumentElementsTableRepeatTableHeaderRow()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void RepeatHeaderRows()
        {
        // >> radrichtextbox-document-elements-table-repeat-table-header-row-block_1-cs
        TableRow row = new TableRow();
        row.RepeatOnEveryPage = true;
// << radrichtextbox-document-elements-table-repeat-table-header-row-block_1-cs

// >> radrichtextbox-document-elements-table-repeat-table-header-row-block_3-cs
	TableRow firstRow = this.radRichTextBox.Document.EnumerateChildrenOfType<TableRow>().First();
	this.radRichTextBox.ChangeTableRowRepeatOnEveryPage(firstRow);
// << radrichtextbox-document-elements-table-repeat-table-header-row-block_3-cs
        }

    }
}