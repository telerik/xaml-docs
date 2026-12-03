using Telerik.Windows.Controls;
using System.Windows;

using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class DocumentElementsTableApi : Window
    {
        public DocumentElementsTableApi()
        {
            this.InitializeComponent();
        }

        private void ConfigureTable()
        {
            // >> radrichtextbox-document-elements-table-api-block_1-cs
            Table table = new Table();
            table.LayoutMode = TableLayoutMode.AutoFit;
            table.CellPadding = new Telerik.Windows.Documents.Layout.Padding(5);
            table.CellSpacing = 10;
            // << radrichtextbox-document-elements-table-api-block_1-cs
        }


        private void AddTableRows()
        {
            // >> radrichtextbox-document-elements-table-api-block_3-cs
            Table table = new Table();

            var row = table.AddRow();
            var row2 = table.AddRowAtIndex(5);
            // << radrichtextbox-document-elements-table-api-block_3-cs
        }


        private void ModifyTable(Table table)
        {
            // >> radrichtextbox-document-elements-table-api-block_5-cs
            radRichTextBox.DeleteTable();
            radRichTextBox.InsertTable(table);
            // << radrichtextbox-document-elements-table-api-block_5-cs

            // >> radrichtextbox-document-elements-table-api-block_7-cs
            radRichTextBox.UnmergeTableCells();
            radRichTextBox.ChangeTableLayoutMode(table, TableLayoutMode.AutoFit);
            // << radrichtextbox-document-elements-table-api-block_7-cs
        }


        private RadRichTextBox radRichTextBox = new RadRichTextBox();

    }
}