Imports System.Windows
Imports Microsoft.Win32

Namespace WpfApplication.SamplesCS.CloudUpload
    Public Partial Class FeaturesCustomOpenFileDialog
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcloudupload-features-custom-open-file-dialog-example_2_setting_createopenfiledialog_the_function_returns_a_dialog_with_a_custom_filter_that_allows_only_text_files-vb
            Me.RadCloudUpload.CreateOpenFileDialog = Function()
                                                         Dim ofd As OpenFileDialog = New OpenFileDialog()
                                                         ofd.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
                                                         Return ofd
                                                     End Function
            ' << radcloudupload-features-custom-open-file-dialog-example_2_setting_createopenfiledialog_the_function_returns_a_dialog_with_a_custom_filter_that_allows_only_text_files-vb
        End Sub


    End Class
End Namespace
