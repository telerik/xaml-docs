using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Spreadsheet.Controls;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class SheetSelector : Window
    {
        public SheetSelector()
        {
            this.InitializeComponent();
        }

        private void OnOptionAClick(object sender, RoutedEventArgs e)
        {
        }

        private void OnOptionBClick(object sender, RoutedEventArgs e)
        {
        }

        private class Example1
        {
            // >> radspreadsheet-sheet-selector-block_3-cs
            private void RadSpreadsheet_Loaded(object sender, RoutedEventArgs e)
            {
                var spreadsheet = (RadSpreadsheet)sender;

                // remove the last two options
                spreadsheet.SheetSelectorContextMenu.Items.RemoveAt(spreadsheet.SheetSelectorContextMenu.Items.Count - 1);
                spreadsheet.SheetSelectorContextMenu.Items.RemoveAt(spreadsheet.SheetSelectorContextMenu.Items.Count - 1);

                // add a new option
                var newMenuItem = new RadMenuItem();
                newMenuItem.Header = "My option";
                newMenuItem.Click += (s, args) =>
                {
                    // implement the click logic here
                };
                spreadsheet.SheetSelectorContextMenu.Items.Add(newMenuItem);
            }
            // << radspreadsheet-sheet-selector-block_3-cs
        }

        private class Example2
        {
            private RadContextMenu newRadContextMenuInstance;

            // >> radspreadsheet-sheet-selector-block_5-cs
            private void RadSpreadsheet_Loaded(object sender, RoutedEventArgs e)
            {
                var spreadsheet = (RadSpreadsheet)sender;
                var sheetSelector = spreadsheet.FindChildByType<RadSpreadsheetSheetSelector>();

                // getting the menu
                RadContextMenu contextMenu = sheetSelector.GetContextMenu();

                // setting the menu
                sheetSelector.SetContextMenu(newRadContextMenuInstance);
            }
            // << radspreadsheet-sheet-selector-block_5-cs
        }

    }
}