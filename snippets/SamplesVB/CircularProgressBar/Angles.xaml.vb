Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.CircularProgressBar
    Public Partial Class Angles
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcircularprogressbar-angles-setting_start_and_end_angles_in_code-vb
            Dim radCircularProgressBar As RadCircularProgressBar = New RadCircularProgressBar()
            radCircularProgressBar.Value = 0.5
            radCircularProgressBar.SecondaryValue = 0.75
            radCircularProgressBar.StartAngle = 220
            radCircularProgressBar.EndAngle = 500
            ' << radcircularprogressbar-angles-setting_start_and_end_angles_in_code-vb
        End Sub


    End Class
End Namespace
