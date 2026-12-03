using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Cloud.Controls;

namespace WpfApplication.SamplesCS.CloudUpload
{
    public partial class FeaturesLimitingSimultaneousUploads : Window
    {
        RadCloudUpload cloudUpload;
        public FeaturesLimitingSimultaneousUploads()
        {
            this.InitializeComponent();
            // >> radcloudupload-features-limiting-simultaneous-uploads-example_2_setting_the_maximumsimultaneousuploadscount_property_in_code-cs
            this.cloudUpload.MaximumSimultaneousUploadsCount = 5;
            // << radcloudupload-features-limiting-simultaneous-uploads-example_2_setting_the_maximumsimultaneousuploadscount_property_in_code-cs
        }


    }
}