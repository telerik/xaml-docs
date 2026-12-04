using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.FileDialogs;

namespace WpfApplication.SamplesCS.FilePathPicker
{
    public partial class FeaturesCommands : Window
    {
        public FeaturesCommands()
        {
            this.InitializeComponent();
        }

        private void ExecuteShowDialog()
        {
            // >> radfilepathpicker-features-commands-example_2_executing_the_showdialog_command_in_code-cs
            RadFilePathPickerCommands.ShowDialog.Execute(null, this.filePathPicker);
            // << radfilepathpicker-features-commands-example_2_executing_the_showdialog_command_in_code-cs
        }
    }
}