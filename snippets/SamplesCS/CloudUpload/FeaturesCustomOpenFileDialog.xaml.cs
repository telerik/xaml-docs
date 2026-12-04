using Telerik.Windows.Controls;
using System.Windows;
using Microsoft.Win32;

namespace WpfApplication.SamplesCS.CloudUpload
{
    public partial class FeaturesCustomOpenFileDialog : Window
    {
        public FeaturesCustomOpenFileDialog()
        {
            this.InitializeComponent();
            // >> radcloudupload-features-custom-open-file-dialog-example_2_setting_createopenfiledialog_the_function_returns_a_dialog_with_a_custom_filter_that_allows_only_text_files-cs
            this.RadCloudUpload.CreateOpenFileDialog = () =>
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
                return ofd;
            };
            // << radcloudupload-features-custom-open-file-dialog-example_2_setting_createopenfiledialog_the_function_returns_a_dialog_with_a_custom_filter_that_allows_only_text_files-cs
        }


    }
}