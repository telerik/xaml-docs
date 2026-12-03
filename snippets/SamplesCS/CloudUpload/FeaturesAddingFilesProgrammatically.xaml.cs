using System.IO;
using System.Windows;
using Telerik.Windows.Cloud.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.CloudUpload
{
    public partial class FeaturesAddingFilesProgrammatically : Window
    {
        RadCloudUpload cloudUpload;
        public FeaturesAddingFilesProgrammatically()
        {
            this.InitializeComponent();
            FileStream fileStream = new FileStream("C:\\Path\\To\\Your\\File.txt", FileMode.Open, FileAccess.Read);
            // >> radcloudupload-features-adding-files-programmatically-example_1_add_a_file_using_the_radcloudupload_addfile_method-cs
            this.cloudUpload.AddFile("theNameOfTheFileToBeAdded", fileStream, true);
            // << radcloudupload-features-adding-files-programmatically-example_1_add_a_file_using_the_radcloudupload_addfile_method-cs
        }


    }
}