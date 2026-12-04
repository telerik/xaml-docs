using Telerik.Windows.Controls;
using System.Windows;

using System;
using System.Linq;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsTableWorkingWithTables : Window
    {
        public DocumentElementsTableWorkingWithTables()
        {
            this.InitializeComponent();
        }

        private void CreateTableDocument()
        {
        // >> radrichtextbox-document-elements-table-working-with-tables-block_1-cs
        RadDocument document = new RadDocument();
        Section section = new Section();

        Table table = new Table();
        table.StyleName = RadDocumentDefaultStyles.DefaultTableGridStyleName;

    TableRow row1 = new TableRow();

        TableCell cell1 = new TableCell();
        Paragraph p1 = new Paragraph();
        Span s1 = new Span();
        s1.Text = "Cell 1";
    p1.Inlines.Add(s1);
    cell1.Blocks.Add(p1);
    row1.Cells.Add(cell1);

    TableCell cell2 = new TableCell();
        Paragraph p2 = new Paragraph();
        Span s2 = new Span();
        s2.Text = "Cell 2";
    p2.Inlines.Add(s2);
    cell2.Blocks.Add(p2);
    row1.Cells.Add(cell2);
    table.Rows.Add(row1);

    TableRow row2 = new TableRow();

        TableCell cell3 = new TableCell();
        cell3.ColumnSpan = 2;
    Paragraph p3 = new Paragraph();
        Span s3 = new Span();
        s3.Text = "Cell 3";
    p3.Inlines.Add(s3);
    cell3.Blocks.Add(p3);
    row2.Cells.Add(cell3);
    table.Rows.Add(row2);

    section.Blocks.Add(new Paragraph());
    section.Blocks.Add(table);
    section.Blocks.Add(new Paragraph());
    document.Sections.Add(section);

    this.radRichTextBox.Document = document;
// << radrichtextbox-document-elements-table-working-with-tables-block_1-cs
        }


        private void InsertTableWithHeaders()
        {
// >> radrichtextbox-document-elements-table-working-with-tables-block_3-cs
    Table table = new Table();
        table.StyleName = RadDocumentDefaultStyles.DefaultTableGridStyleName;

    //add header
    TableRow headerRow1 = new TableRow();

        TableCell cell = CreateCellWithText("Customer Contanct");
        cell.ColumnSpan = 3;
    cell.RowSpan = 2;
    headerRow1.Cells.Add(cell);

    cell = CreateCellWithText("Details");
        cell.ColumnSpan = 5;
    headerRow1.Cells.Add(cell);

    TableRow headerRow2 = new TableRow();

        cell = CreateCellWithText("Address");
        cell.ColumnSpan = 3;
    headerRow2.Cells.Add(cell);


    cell = CreateCellWithText("Contact");
        cell.ColumnSpan = 2;
    headerRow2.Cells.Add(cell);

    TableRow headerRow3 = new TableRow();

        cell = CreateCellWithText("Comapny Name");
        headerRow3.Cells.Add(cell);

    cell = CreateCellWithText("Contanct Name");
        headerRow3.Cells.Add(cell);

    cell = CreateCellWithText("Contanct Title");
        headerRow3.Cells.Add(cell);

    cell = CreateCellWithText("Address");
        headerRow3.Cells.Add(cell);

    cell = CreateCellWithText("City");
        headerRow3.Cells.Add(cell);

    cell = CreateCellWithText("Country");
        headerRow3.Cells.Add(cell);

    cell = CreateCellWithText("Phone");
        headerRow3.Cells.Add(cell);

    cell = CreateCellWithText("Fax");
        headerRow3.Cells.Add(cell);

    table.Rows.Add(headerRow1);
    table.Rows.Add(headerRow2);
    table.Rows.Add(headerRow3);

    //add data rows
    for (int i = 0; i< 3; i++)
    {
        TableRow row = new TableRow();
        for (int j = 0; j< 8; j++)
        {
            row.Cells.Add(new TableCell());

        }
    table.Rows.Add(row);
    }

radRichTextBox.InsertTable(table);
// << radrichtextbox-document-elements-table-working-with-tables-block_3-cs
        }


        private void EnumerateTables()
        {
// >> radrichtextbox-document-elements-table-working-with-tables-block_5-cs
var tables = radRichTextBox.Document.EnumerateChildrenOfType<Table>();
// << radrichtextbox-document-elements-table-working-with-tables-block_5-cs
        }


        private void PrintTableContents()
        {
// >> radrichtextbox-document-elements-table-working-with-tables-block_7-cs
var table = radRichTextBox.Document.EnumerateChildrenOfType<Table>().FirstOrDefault();
if (table != null)
{
    foreach (TableRow row in table.Rows)
    {
        foreach (TableCell cell in row.Cells)
        {
            var content = cell.EnumerateChildrenOfType<Span>().FirstOrDefault();
            if (content != null)
            {
                Console.WriteLine(content.Text);
            }

        }
    }
}
// << radrichtextbox-document-elements-table-working-with-tables-block_7-cs
        }


        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private static TableCell CreateCellWithText(string text)
        {
            var cell = new TableCell();
            var paragraph = new Paragraph();
            paragraph.Inlines.Add(new Span(text));
            cell.Blocks.Add(paragraph);
            return cell;
        }

    }
}