using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Layout;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class HowToGuidelinesForPrintingWithRaddocument : Window
    {
        public HowToGuidelinesForPrintingWithRaddocument()
        {
            this.InitializeComponent();
        }

        private void CreateTable()
        {
        // >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_1-cs
        Table table = new Table();
        TableRow row1 = new TableRow();
        TableRow row2 = new TableRow();
        TableCell cell11 = new TableCell() { ColumnSpan = 2 };
        TableCell cell12 = new TableCell();
        TableCell cell21 = new TableCell();
        TableCell cell22 = new TableCell() { ColumnSpan = 2 };

        row1.Cells.Add(cell11);
	row1.Cells.Add(cell12);
	row2.Cells.Add(cell21);
	row2.Cells.Add(cell22);
	
	table.Rows.Add(row1);
	table.Rows.Add(row2);
// << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_1-cs
        }

        private void SetCellWidth(TableCell cell, double width)
        {
// >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_2-cs
	cell.PreferredWidth = new TableWidthUnit(TableWidthUnitType.Fixed, width);
        // << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_2-cs
        }

        private void CreatePaddedCell()
        {
        // >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_3-cs
        TableCell cell11 = new TableCell() { Padding = new Padding(20) };
        // << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_3-cs
        }

        // >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_4-cs
        private void AddContentToCell(TableCell cell)
        {
            Paragraph paragraph1 = new Paragraph();
            Paragraph paragraph2 = new Paragraph();
            Span span1 = new Span("Some text in the first paragraph");
            paragraph1.Inlines.Add(span1);

            cell.Blocks.Add(paragraph1);
            cell.Blocks.Add(paragraph2);
        }
        // << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_4-cs

        private void AddParagraphs(Section section)
        {
        // >> radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_5-cs
        Paragraph paragraph = new Paragraph();
        Span span = new Span("Text in the first paragraph");
        paragraph.Inlines.Add(span);
	Paragraph emptyParagraph = new Paragraph();

        section.Blocks.Add(paragraph);
	section.Blocks.Add(emptyParagraph);
// << radrichtextbox-how-to-guidelines-for-printing-with-raddocument-block_5-cs
        }

    }
}