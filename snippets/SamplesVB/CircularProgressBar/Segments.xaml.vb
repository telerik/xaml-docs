Imports System.Windows

Namespace WpfApplication.SamplesCS.CircularProgressBar
    Public Partial Class Segments
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

        End Sub


        Private Sub FirstMethod()
            ' >> radcircularprogressbar-segments-setting_the_segments_count_in_code-vb
            Dim radCircularProgressBar As Telerik.Windows.Controls.RadCircularProgressBar = New Telerik.Windows.Controls.RadCircularProgressBar()
            radCircularProgressBar.Value = 0.7
            radCircularProgressBar.Segments = 5
            ' << radcircularprogressbar-segments-setting_the_segments_count_in_code-vb
        End Sub

        Private Sub Method()
            ' >> radcircularprogressbar-segments-rounding_all_segments_in_code-vb
            Dim radCircularProgressBar As Telerik.Windows.Controls.RadCircularProgressBar = New Telerik.Windows.Controls.RadCircularProgressBar()
            radCircularProgressBar.Value = 0.75
            radCircularProgressBar.Segments = 4
            radCircularProgressBar.SegmentsDensity = 0.75
            radCircularProgressBar.UseRoundedSegments = True
            ' << radcircularprogressbar-segments-rounding_all_segments_in_code-vb
        End Sub
    End Class
End Namespace
