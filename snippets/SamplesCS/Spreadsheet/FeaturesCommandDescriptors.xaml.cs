using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.Spreadsheet.Worksheets.Commands.Descriptors;
using Telerik.Windows.Controls.Spreadsheet.Worksheets;
using Telerik.Windows.Controls.Spreadsheet.Commands.Descriptors;
using System.Windows.Input;
using System;

namespace WpfApplication.SamplesCS.Spreadsheet
{
    public partial class FeaturesCommandDescriptors : Window
    {
        private RadSpreadsheet radSpreadsheet;

        public FeaturesCommandDescriptors()
        {
            this.InitializeComponent();
        }

        // >> radspreadsheet-features-command-descriptors-block_1-cs

        class CustomDescriptors : WorksheetCommandDescriptors
        {
            private ICommand openCommand;
            private CommandDescriptor openFile;
            RadWorksheetEditor owner;

            public CustomDescriptors(RadWorksheetEditor owner) : base(owner)
            {
                this.owner = owner;
                InitializeCommands();
            }
            public override CommandDescriptor OpenFile
            {
                get
                {
                    return openFile;
                }
            }

            private void InitializeCommands()
            {
                this.openCommand = new DelegateCommand((p) =>
                {
                    MessageBox.Show("Open command executed.");
                });
                openFile = new CommandDescriptor(openCommand);
                this.owner.KeyBindings.RegisterCommand(new DelegateCommand(p => { this.openCommand.Execute(null); }), Key.O, ModifierKeys.Control, null);

            }
        }


        // << radspreadsheet-features-command-descriptors-block_1-cs

        // >> radspreadsheet-features-command-descriptors-block_2-cs

        private void RadSpreadsheet_ActiveSheetEditorChanged(object sender, EventArgs e)
        {
            RadWorksheetEditor editor = (RadWorksheetEditor)this.radSpreadsheet.ActiveSheetEditor;
            if (editor != null)
            {
                editor.RadWorksheetCommandDescriptors = new CustomDescriptors(editor);
            }

        }



        // << radspreadsheet-features-command-descriptors-block_2-cs

    }
}