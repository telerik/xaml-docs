Imports System.Windows
Imports Telerik.Windows.Cloud.Controls

Namespace WpfApplication.SamplesCS.CloudUpload
    Public Partial Class FeaturesLimitingSimultaneousUploads
        Inherits Window
        Private cloudUpload As RadCloudUpload
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcloudupload-features-limiting-simultaneous-uploads-example_2_setting_the_maximumsimultaneousuploadscount_property_in_code-vb
            cloudUpload.MaximumSimultaneousUploadsCount = 5
            ' << radcloudupload-features-limiting-simultaneous-uploads-example_2_setting_the_maximumsimultaneousuploadscount_property_in_code-vb
        End Sub


    End Class
End Namespace
