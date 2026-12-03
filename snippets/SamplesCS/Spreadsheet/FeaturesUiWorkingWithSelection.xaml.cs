using System;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.Spreadsheet.Worksheets;
using Telerik.Documents.Spreadsheet.Expressions.Functions;
using Telerik.Documents.Spreadsheet.Model;
using Telerik.Documents.Spreadsheet.Model.Shapes;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesUiWorkingWithSelection : Window
    {
        RadSpreadsheet radSpreadsheet;
        RadSpreadsheet spreadsheet;
        private CellIndex start;
        private CellIndex end;
        private Worksheet worksheet;

        private void Selection_SelectionChanged(object sender, EventArgs e)
        {
        }

        public FeaturesUiWorkingWithSelection()
        {
            this.InitializeComponent();
            void Block1Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_1-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;
                selection.ActiveCellMode = ActiveCellMode.Edit;
                // << radspreadsheet-features-ui-working-with-selection-block_1-cs
            }

            void Wrapper()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_3-cs
                Selection selection = this.spreadsheet.ActiveWorksheetEditor.Selection;
                CellRange selectedCells = selection.ActiveRange.SelectedCellRange;
                CellIndex startIndex = selectedCells.FromIndex;
                CellIndex endIndex = selectedCells.ToIndex;

                for (int column = startIndex.ColumnIndex; column <= endIndex.ColumnIndex; column++)
                {
                    for (int row = startIndex.RowIndex; row <= endIndex.RowIndex; row++)
                    {
                        object value = worksheet.Cells[row, column].GetValue().Value.RawValue;
                        // execute your logic here
                    }
                }
                // << radspreadsheet-features-ui-working-with-selection-block_3-cs
            }


            void Block4Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_4-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;
                selection.Select(new CellIndex(0, 0), false);
                // << radspreadsheet-features-ui-working-with-selection-block_4-cs
            }

            void Block6Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_6-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;
                selection.Select(new CellRange(0, 0, 2, 2));
                // << radspreadsheet-features-ui-working-with-selection-block_6-cs
            }

            void Block8Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_8-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;
                selection.Select(6, 1, 2, 4);
                // << radspreadsheet-features-ui-working-with-selection-block_8-cs
            }

            void Block10Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_10-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;

                FloatingImage image = this.radSpreadsheet.ActiveWorksheet.Images.First() as FloatingImage;
                selection.Select(image);
                // << radspreadsheet-features-ui-working-with-selection-block_10-cs
            }

            void Block12Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_12-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;

                FloatingImage image2 = this.radSpreadsheet.ActiveWorksheet.Images.ElementAt(1) as FloatingImage;
                selection.Select(image2, true);
                // << radspreadsheet-features-ui-working-with-selection-block_12-cs
            }

            void Block14Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_14-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;
                selection.SelectAll();

                CellRange usedRange = this.radSpreadsheet.ActiveWorksheet.UsedCellRange;
                selection.Select(usedRange);
                // << radspreadsheet-features-ui-working-with-selection-block_14-cs
            }

            // >> radspreadsheet-features-ui-working-with-selection-block_16-cs
            this.radSpreadsheet.ActiveWorksheetEditor.Selection.SelectionChanged += this.Selection_SelectionChanged;
            // << radspreadsheet-features-ui-working-with-selection-block_16-cs

            void Block18Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_18-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;
                selection.BeginUpdate();

                selection.Select(new CellRange(4, 3, 8, 5));
                selection.Select(new CellRange(5, 2, 3, 3), clearSelection: false);
                selection.Select(new CellIndex(2, 1), clearSelection: false);

                selection.EndUpdate();
                // << radspreadsheet-features-ui-working-with-selection-block_18-cs
            }

            void Block20Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_20-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;
                selection.Select(new CellRange(4, 3, 8, 5));

                SelectionState selectionState = selection.CreateSelectionState();

                selection.Select(new CellRange(5, 2, 3, 3), clearSelection: false);
                selection.Select(new CellIndex(2, 1), clearSelection: false);

                selection.RestoreSelectionState(selectionState);
                // << radspreadsheet-features-ui-working-with-selection-block_20-cs
            }

            void Block22Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_22-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;

                FillSelection fillSelection = selection.FillSelection;
                fillSelection.IsEnabled = false;
                // << radspreadsheet-features-ui-working-with-selection-block_22-cs
            }

            void Block24Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_24-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;
                CellRange currentRegion = selection.CurrentRegion;
                // << radspreadsheet-features-ui-working-with-selection-block_24-cs
            }

            void Block25Method()
            {
                // >> radspreadsheet-features-ui-working-with-selection-block_25-cs
                Selection selection = this.radSpreadsheet.ActiveWorksheetEditor.Selection;
                CellPosition activePosition = selection.ActiveRange.ActivePosition;

                bool result = activePosition.SelectCurrentRegion();
                //or
                selection.Select(selection.CurrentRegion);
                // << radspreadsheet-features-ui-working-with-selection-block_25-cs
            }
        }



    }
}