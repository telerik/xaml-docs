using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.FileDialogs;

namespace WpfApplication.SamplesCS.FilePathPicker
{
    public partial class FeaturesCommands2 : Window
    {
        public FeaturesCommands2()
        {
            this.InitializeComponent();
        }

        private void ExecuteClear()
        {
            // >> radfilepathpicker-features-commands-example_4_executing_the_clear_command_in_code-cs
            RadFilePathPickerCommands.Clear.Execute(null, this.filePathPicker);
            // << radfilepathpicker-features-commands-example_4_executing_the_clear_command_in_code-cs
        }
    }
}
