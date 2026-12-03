Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ProgressBar
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetValueRange()
            ' >> radprogressbar-getting-started-block_2-vb
            Dim progressBar As RadProgressBar = New RadProgressBar()
            progressBar.Minimum = -50
            progressBar.Maximum = 50
            progressBar.Value = 10
            ' << radprogressbar-getting-started-block_2-vb
        End Sub

        Private Sub SetOrientation()
            ' >> radprogressbar-getting-started-block_4-vb
            Dim progressBar As RadProgressBar = New RadProgressBar()
            progressBar.Minimum = -50
            progressBar.Maximum = 50
            progressBar.Value = 10
            progressBar.Width = 8
            progressBar.Height = 200
            progressBar.Orientation = Orientation.Vertical
            ' << radprogressbar-getting-started-block_4-vb
        End Sub

        Private Sub SetIndeterminate()
            ' >> radprogressbar-getting-started-block_6-vb
            Dim progressBar As RadProgressBar = New RadProgressBar()
            progressBar.IsIndeterminate = True
            ' << radprogressbar-getting-started-block_6-vb
        End Sub

    End Class
End Namespace
