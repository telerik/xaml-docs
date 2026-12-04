Imports System.Windows
Imports Telerik.Windows.Controls.FileDialogs

Namespace WpfApplication.SamplesCS.FilePathPicker
    Public Partial Class FeaturesCommands2
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub ExecuteClear()
            ' >> radfilepathpicker-features-commands-example_4_executing_the_clear_command_in_code-vb
            RadFilePathPickerCommands.Clear.Execute(Nothing, Me.filePathPicker)
            ' << radfilepathpicker-features-commands-example_4_executing_the_clear_command_in_code-vb
        End Sub
    End Class
End Namespace
