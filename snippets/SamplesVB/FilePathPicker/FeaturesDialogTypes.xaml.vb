Imports Telerik.Windows.Controls
Imports System.Windows
Imports Microsoft.Win32

Namespace WpfApplication.SamplesCS.FilePathPicker
    Public Partial Class FeaturesDialogTypes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radfilepathpicker-features-dialog-types-example_1_defining_radfilepathpicker-vb
        Private Sub RadFilePathPicker_DialogOpening(sender As Object, e As Telerik.Windows.Controls.FileDialogs.DialogOpeningEventArgs)
            e.Cancel = True

            Dim dialog As OpenFileDialog = New OpenFileDialog()
            If dialog.ShowDialog() = True Then
                Dim picker As RadFilePathPicker = TryCast(sender, RadFilePathPicker)

                If picker IsNot Nothing Then
                    picker.FilePath = dialog.FileName
                End If
            End If
        End Sub
        ' << radfilepathpicker-features-dialog-types-example_1_defining_radfilepathpicker-vb
    End Class
End Namespace
