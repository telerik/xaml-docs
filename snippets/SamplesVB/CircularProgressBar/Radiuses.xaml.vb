Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.CircularProgressBar
    Public Partial Class Radiuses
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcircularprogressbar-radiuses-changing_the_track_and_progress_indicators_radiuses_in_code-vb
            Dim radCircularProgressBar As RadCircularProgressBar = New RadCircularProgressBar()
            radCircularProgressBar.Value = 0.5
            radCircularProgressBar.SecondaryValue = 0.75

            radCircularProgressBar.UseRoundedSegments = True

            radCircularProgressBar.IndicatorStartRadius = 0.75
            radCircularProgressBar.IndicatorEndRadius = 1

            radCircularProgressBar.TrackStartRadius = 0.85
            radCircularProgressBar.TrackEndRadius = 0.9
            ' << radcircularprogressbar-radiuses-changing_the_track_and_progress_indicators_radiuses_in_code-vb
        End Sub


    End Class
End Namespace
