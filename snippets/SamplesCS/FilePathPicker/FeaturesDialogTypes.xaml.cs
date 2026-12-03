using Telerik.Windows.Controls;
using System.Windows;
using Microsoft.Win32;

namespace WpfApplication.SamplesCS.FilePathPicker
{
    public partial class FeaturesDialogTypes : Window
    {
        public FeaturesDialogTypes()
        {
            this.InitializeComponent();
        }

        // >> radfilepathpicker-features-dialog-types-example_1_defining_radfilepathpicker-cs
        private void RadFilePathPicker_DialogOpening(object sender, Telerik.Windows.Controls.FileDialogs.DialogOpeningEventArgs e)
        {
            e.Cancel = true;

            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == true)
            {
                RadFilePathPicker picker = sender as RadFilePathPicker;

                if (picker != null)
                {
                    picker.FilePath = dialog.FileName;
                }
            }
        }
        // << radfilepathpicker-features-dialog-types-example_1_defining_radfilepathpicker-cs
    }
}