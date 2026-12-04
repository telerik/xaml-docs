Imports System.Windows
Imports System.Diagnostics
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class EventsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radrichtextbox-events-overview-block_1-vb
        Private Sub RadRichTextBox_HyperlinkClicked(sender As Object, e As HyperlinkClickedEventArgs)
            Dim link = e.URL
            If link.EndsWith("exe") Then
                e.Handled = True
                Dim Result = MessageBox.Show("You are about to open an executable file. Do you want to proceed", "Possible unsafe link", MessageBoxButton.YesNo, MessageBoxImage.Question)

                If Result = MessageBoxResult.Yes Then
                    Call Process.Start(New ProcessStartInfo() With {
    .FileName = link,
    .UseShellExecute = True
})
                End If
            End If
        End Sub
        ' << radrichtextbox-events-overview-block_1-vb

    End Class
End Namespace
