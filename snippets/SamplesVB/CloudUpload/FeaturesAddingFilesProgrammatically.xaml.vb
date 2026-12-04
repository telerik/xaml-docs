Imports System.IO
Imports System.Windows
Imports Telerik.Windows.Cloud.Controls

Namespace WpfApplication.SamplesCS.CloudUpload
    Public Partial Class FeaturesAddingFilesProgrammatically
        Inherits Window
        Private cloudUpload As RadCloudUpload
        Public Sub New()
            Me.InitializeComponent()
            Dim fileStream As FileStream = New FileStream("C:\Path\To\Your\File.txt", FileMode.Open, FileAccess.Read)
            ' >> radcloudupload-features-adding-files-programmatically-example_1_add_a_file_using_the_radcloudupload_addfile_method-vb
            cloudUpload.AddFile("theNameOfTheFileToBeAdded", fileStream, True)
            ' << radcloudupload-features-adding-files-programmatically-example_1_add_a_file_using_the_radcloudupload_addfile_method-vb
        End Sub


    End Class
End Namespace
