using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Spreadsheet.Worksheets;
using System.Windows.Input;
using Telerik.Documents.Spreadsheet.Model;
using System;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class HowtoGetCellFromPoint : Window
    {
        private RadSpreadsheet radSpreadsheet;

        public HowtoGetCellFromPoint()
        {
            this.InitializeComponent();
        }

        // >> radspreadsheet-howto-get-cell-from-point-block_1-cs

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var worksheetEditor = this.radSpreadsheet.ActiveWorksheetEditor;
            if (worksheetEditor != null)
            {
                var presenter = worksheetEditor.ActivePresenter as NormalWorksheetEditorPresenter;
                presenter.PreviewMouseMove += Presenter_PreviewMouseMove;
            }
        }

        private void Presenter_PreviewMouseMove(object sender, MouseEventArgs e)
        {
            var presenter = sender as NormalWorksheetEditorPresenter;
            Point position = e.GetPosition(presenter);

            CellIndex clickedCellIndex = presenter.GetCellIndexFromViewPoint(position);
            string clickValue = String.Format("Hovered!");
            this.radSpreadsheet.ActiveWorksheet.Cells[clickedCellIndex].SetValue(clickValue);
        }

        // << radspreadsheet-howto-get-cell-from-point-block_1-cs

    }
}