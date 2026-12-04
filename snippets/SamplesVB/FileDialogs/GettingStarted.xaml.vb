Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private theHostWindowInstance As Window

        Private Sub Example1Method()
            ' >> radfiledialogs-getting-started-example_1_opening_a_dialog-vb
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.Owner = theHostWindowInstance
            openFileDialog.ShowDialog()
            If openFileDialog.DialogResult = True Then
                Dim selectedFileName = openFileDialog.FileName
            End If
            ' << radfiledialogs-getting-started-example_1_opening_a_dialog-vb
        End Sub
    End Class
End Namespace
