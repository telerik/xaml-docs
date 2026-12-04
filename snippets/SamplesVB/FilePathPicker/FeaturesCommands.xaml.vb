Imports System.Windows
Imports Telerik.Windows.Controls.FileDialogs

Namespace WpfApplication.SamplesCS.FilePathPicker
    Public Partial Class FeaturesCommands
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ExecuteShowDialog()
            ' >> radfilepathpicker-features-commands-example_2_executing_the_showdialog_command_in_code-vb
            RadFilePathPickerCommands.ShowDialog.Execute(Nothing, Me.filePathPicker)
            ' << radfilepathpicker-features-commands-example_2_executing_the_showdialog_command_in_code-vb
        End Sub
    End Class
End Namespace
