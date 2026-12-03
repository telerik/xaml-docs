using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Spreadsheet.Dialogs;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesUiWorksheetEditorDialogs : Window
    {
        private RadSpreadsheet radSpreadsheet;

        public FeaturesUiWorksheetEditorDialogs()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radspreadsheet-features-ui-worksheet-editor-dialogs-block_1-cs
            var findAndReplaceDialog = this.radSpreadsheet.ActiveWorksheetEditor.Dialogs.FindAndReplaceDialog;
            // << radspreadsheet-features-ui-worksheet-editor-dialogs-block_1-cs
        }

        // >> radspreadsheet-features-ui-worksheet-editor-dialogs-block_2-cs
        public class CustomFindAndReplaceDialogContent : FindAndReplaceDialogContent
        {
            public CustomFindAndReplaceDialogContent()
            {
            }

            protected override void OnKeyDown(KeyEventArgs e)
            {
                if (e.Key == Key.Escape)
                {
                    this.Close();
                }
                else if (e.Key == Key.Enter)
                {
                    FindNextCommand.Execute(null);
                }
            }
        }
        // << radspreadsheet-features-ui-worksheet-editor-dialogs-block_2-cs

        private void Block3Method()
        {
            // >> radspreadsheet-features-ui-worksheet-editor-dialogs-block_3-cs
            this.radSpreadsheet.ActiveWorksheetEditor.Dialogs.FindAndReplaceDialog = new CustomFindAndReplaceDialogContent();
            // << radspreadsheet-features-ui-worksheet-editor-dialogs-block_3-cs
        }
    }
}