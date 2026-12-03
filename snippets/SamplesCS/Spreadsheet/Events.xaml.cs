using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Spreadsheet.Worksheets;
using System;
using Telerik.Documents.Spreadsheet.PropertySystem;
using Telerik.Documents.Spreadsheet.Model;
using System.Diagnostics;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }
        RadSpreadsheet radSpreadsheet;

        // >> radspreadsheet-events-block_1-cs

        public void AttachToMessageShowingEvent()
        {
            this.radSpreadsheet.MessageShowing += radSpreadsheet_MessageShowing;
        }

        private void radSpreadsheet_MessageShowing(object sender, Telerik.Windows.Controls.Spreadsheet.MessageShowingEventArgs e)
        {
            if (e.NotificationType == Telerik.Windows.Controls.Spreadsheet.Dialogs.MessageBoxNotificationType.ProtectedWorksheetError)
            {
                e.IsHandled = true;
            }
        }
        // << radspreadsheet-events-block_1-cs

        // >> radspreadsheet-events-block_3-cs
        private void radSpreadsheet_WorkbookCommandExecuting(object sender, Telerik.Documents.Spreadsheet.Commands.CommandExecutingEventArgs e)
        {
            if (e.CommandName == "AddShapeCommand")
            {
                e.Cancel();
            }
        }
        // << radspreadsheet-events-block_3-cs

        // >> radspreadsheet-events-block_5-cs
        private void RadSpreadsheet_ActiveSheetEditorChanged(object sender, EventArgs e)
        {
            RadWorksheetEditor editor = (RadWorksheetEditor)this.radSpreadsheet.ActiveSheetEditor;
            editor.HyperlinkClicked += this.RadWorksheetEditor_HyperlinkClicked;
        }

        private void RadWorksheetEditor_HyperlinkClicked(object sender, Telerik.Windows.Controls.Spreadsheet.Worksheets.MouseHandlers.HyperlinkClickedEventArgs e)
        {
            if (e.Url.EndsWith("exe"))
            {
                e.Handled = true;
                MessageBoxResult Result = MessageBox.Show("You are about to open an executable file. Do you want to proceed?", "Possible unsafe link", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (Result == MessageBoxResult.Yes)
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = e.Url,
                        UseShellExecute = true
                    });
                }
            }
        }
        // << radspreadsheet-events-block_5-cs

        // >> radspreadsheet-events-block_6-cs
        private void RadWorksheetEditor_HyperlinkClicked1(object sender, Telerik.Windows.Controls.Spreadsheet.Worksheets.MouseHandlers.HyperlinkClickedEventArgs e)
        {
            CellIndex cellIndex = e.CellIndex;
        }
        // << radspreadsheet-events-block_6-cs

        // >> radspreadsheet-events-block_7-cs
        public void AttachToCellPropertyChangedEvent()
        {
            this.radSpreadsheet.ActiveWorksheet.Cells.CellPropertyChanged += Cells_CellPropertyChanged;
        }

        private void Cells_CellPropertyChanged(object sender, CellPropertyChangedEventArgs e)
        {
            if (e.Property == CellPropertyDefinitions.FillProperty)
            {
                MessageBox.Show("The fill of a cell was changed!");
            }
        }
        // << radspreadsheet-events-block_7-cs

    }
}