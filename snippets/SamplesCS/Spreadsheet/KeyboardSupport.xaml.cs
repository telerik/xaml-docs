using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Spreadsheet.Worksheets;
using System.Windows.Input;
using System;
using Telerik.Windows.Controls.Spreadsheet.Worksheets.Commands;
using Telerik.Documents.Spreadsheet.Model;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class KeyboardSupport : Window
    {
        public KeyboardSupport()
        {
            this.InitializeComponent();
        }

        private class Example1
        {
            private RadSpreadsheet radSpreadsheet;

            // >> radspreadsheet-keyboard-support-block_1-cs

            private void RadSpreadsheet_ActiveSheetEditorChanged(object sender, EventArgs e)
            {
                RadWorksheetEditor worksheetEditor = this.radSpreadsheet.ActiveWorksheetEditor;

                if (this.radSpreadsheet.ActiveWorksheetEditor != null)
                {
                    worksheetEditor.KeyBindings.RegisterCommand(worksheetEditor.Commands.UpdateActiveSelectionRangeCommand, Key.Enter, ModifierKeys.None, MovementType.MoveToNextColumn);
                }
            }

            // << radspreadsheet-keyboard-support-block_1-cs
        }

        private class Example2
        {
            private RadSpreadsheet radSpreadsheet;

            // >> radspreadsheet-keyboard-support-block_2-cs

            private void RadSpreadsheet_ActiveSheetEditorChanged(object sender, EventArgs e)
            {
                RadWorksheetEditor worksheetEditor = this.radSpreadsheet.ActiveWorksheetEditor;
                if (worksheetEditor != null)
                {
                    ICommand customPasteCommand = new DelegateCommand((parameter) =>
                        {
                            MessageBox.Show("Custom paste command is executed!");
                        });
                    worksheetEditor.KeyBindings.RegisterCommand(customPasteCommand, Key.V, ModifierKeys.Control, PasteType.Values);
                }
            }

            // << radspreadsheet-keyboard-support-block_2-cs
        }

        private class Example3
        {
            private RadSpreadsheet radSpreadsheet;

            // >> radspreadsheet-keyboard-support-block_3-cs

            private void RadSpreadsheet_ActiveSheetEditorChanged(object sender, EventArgs e)
            {
                RadWorksheetEditor worksheetEditor = this.radSpreadsheet.ActiveWorksheetEditor;
                if (worksheetEditor != null)
                {
                    worksheetEditor.KeyBindings.RegisterCommand(new DelegateCommand((p) => { }), Key.V, ModifierKeys.Control, PasteType.Values);
                }
            }

            // << radspreadsheet-keyboard-support-block_3-cs
        }

    }
}