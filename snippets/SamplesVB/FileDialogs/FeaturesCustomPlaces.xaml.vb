Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class FeaturesCustomPlaces
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Example1Method()
            ' >> radfiledialogs-features-custom-places-block_1-vb
            Dim saveFileDialog As RadSaveFileDialog = New RadSaveFileDialog()
            saveFileDialog.Owner = Me

            saveFileDialog.CustomPlaces.Add("C:\Users\currentuser\Desktop")
            saveFileDialog.CustomPlaces.Add("C:\Windows\System32")
            saveFileDialog.CustomPlaces.Add("C:\Program Files\")

            saveFileDialog.ShowDialog()
            ' << radfiledialogs-features-custom-places-block_1-vb
        End Sub
    End Class
End Namespace
