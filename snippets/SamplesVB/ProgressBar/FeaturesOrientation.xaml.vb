Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ProgressBar
    Public Partial Class FeaturesOrientation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetHorizontal()
            ' >> radprogressbar-features-orientation-block_2-vb
            Dim progressBar As RadProgressBar = New RadProgressBar()
            progressBar.Orientation = Controls.Orientation.Horizontal
            ' << radprogressbar-features-orientation-block_2-vb
        End Sub

        Private Sub SetVertical()
            ' >> radprogressbar-features-orientation-block_4-vb
            Dim progressBar As RadProgressBar = New RadProgressBar()
            progressBar.Orientation = Controls.Orientation.Vertical
            ' << radprogressbar-features-orientation-block_4-vb
        End Sub

    End Class
End Namespace
