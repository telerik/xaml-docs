Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ProgressBar
    Public Partial Class FeaturesIsindeterminate
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetDeterminate()
            ' >> radprogressbar-features-isindeterminate-block_2-vb
            Dim progressBar As RadProgressBar = New RadProgressBar()
            progressBar.IsIndeterminate = False
            ' << radprogressbar-features-isindeterminate-block_2-vb
        End Sub

        Private Sub SetIndeterminate()
            ' >> radprogressbar-features-isindeterminate-block_4-vb
            Dim progressBar As RadProgressBar = New RadProgressBar()
            progressBar.IsIndeterminate = True
            ' << radprogressbar-features-isindeterminate-block_4-vb
        End Sub

    End Class
End Namespace
