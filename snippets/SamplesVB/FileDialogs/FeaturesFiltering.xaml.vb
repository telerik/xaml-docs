Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.FileDialogs
    Public Partial Class FeaturesFiltering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Example1Method()
            ' >> radfiledialogs-features-filtering-example_1_set_filter_property_of_radopenfiledialog-vb
            Dim openFileDialog As RadOpenFileDialog = New RadOpenFileDialog()
            openFileDialog.FileName = "Document"
            openFileDialog.Filter = "Word Documents|*.doc|Excel Worksheets|*.xls;*.xlsx|" & "PowerPoint Presentations|*.ppt" & "|Office Files|*.doc;*.xls;*.xlsx;*.ppt" & "|Image Files|*.jpg;*.png" & "|Text Files|*.txt;" & "|Archives Files|*.zip;*.rar" & "|All Files|*.*"
            openFileDialog.FilterIndex = 2
            openFileDialog.ShowDialog()
            ' << radfiledialogs-features-filtering-example_1_set_filter_property_of_radopenfiledialog-vb
        End Sub

        Private Sub Example2Method()
            ' >> radfiledialogs-features-filtering-example_2_set_filter_property_of_radsavefiledialog-vb
            Dim saveFileDialog As RadSaveFileDialog = New RadSaveFileDialog()
            saveFileDialog.FileName = "Document"
            saveFileDialog.Filter = "Word Documents|*.doc|Excel Worksheets|*.xls;*.xlsx|" & "PowerPoint Presentations|*.ppt" & "|Office Files|*.doc;*.xls;*.xlsx;*.ppt" & "|Image Files|*.jpg;*.png" & "|Text Files|*.txt;" & "|Archives Files|*.zip;*.rar" & "|All Files|*.*"
            saveFileDialog.FilterIndex = 2
            saveFileDialog.ShowDialog()
            ' << radfiledialogs-features-filtering-example_2_set_filter_property_of_radsavefiledialog-vb
        End Sub
    End Class
End Namespace
