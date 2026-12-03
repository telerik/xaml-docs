using Telerik.Windows.Controls;
using System.Windows;

using System.Linq;
using System.Windows.Media;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsTableFormattingTables : Window
    {
        public DocumentElementsTableFormattingTables()
        {
            this.InitializeComponent();
        }

        // >> radrichtextbox-document-elements-table-formatting-tables-block_1-cs

        public void SetBorders()
        {
            var table = new Table(10, 5);

            var blackBorder = new Telerik.Windows.Documents.Model.Border(2, BorderStyle.Single, Colors.Green);
            var grayBorder = new Telerik.Windows.Documents.Model.Border(3, BorderStyle.Single, Colors.Gray);
            var grayBorder1 = new Telerik.Windows.Documents.Model.Border(1, BorderStyle.Single, Colors.Gray);

            var rows = table.Rows.ToArray();

            for (int row = 0; row < table.Rows.Count; row++)
            {
                var currentRow = rows[row];
                currentRow.Height = 50;
                var cells = currentRow.Cells.ToArray();

                for (int col = 0; col < currentRow.Cells.Count; col++)
                {
                    var currnetCell = cells[col];
                    currnetCell.TextAlignment = Telerik.Windows.Documents.Layout.RadTextAlignment.Center;
                    currnetCell.VerticalAlignment = Telerik.Windows.Documents.Layout.RadVerticalAlignment.Center;

                    if (row == 0)
                    {
                        currnetCell.Borders = new TableCellBorders(blackBorder, grayBorder1, blackBorder, grayBorder);
                    }
                    else
                    {
                        currnetCell.Borders = new TableCellBorders(blackBorder, grayBorder1, blackBorder, grayBorder1);
                    }

                    if (col % 2 == 0)
                    {
                        currnetCell.Background = Color.FromArgb(117, 220, 220, 220);
                    }

                }
            }

            SetTableData(table);

            var editor = new RadDocumentEditor(this.radRichTextBox.Document);
            editor.InsertTable(table);
        }

        // << radrichtextbox-document-elements-table-formatting-tables-block_1-cs

        private void ApplyTableStyle()
        {
        // >> radrichtextbox-document-elements-table-formatting-tables-block_3-cs

        var table = new Table(10, 5);
        table.StyleName = RadDocumentDefaultStyles.TableGridLightStyleName;

// << radrichtextbox-document-elements-table-formatting-tables-block_3-cs
        }


        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        private static void SetTableData(Table table)
        {
            int rowNumber = 1;
            foreach (var row in table.Rows)
            {
                int columnNumber = 1;
                foreach (var cell in row.Cells)
                {
                    var paragraph = new Paragraph();
                    paragraph.Inlines.Add(new Span($"Row {rowNumber}, column {columnNumber}"));
                    cell.Blocks.Add(paragraph);
                    columnNumber++;
                }
                rowNumber++;
            }
        }

    }
}