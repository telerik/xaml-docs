Imports System.Windows

Namespace WpfApplication.SamplesCS.CircularProgressBar
    Public Partial Class States
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


        Private Sub FirstMethod()
            ' >> radcircularprogressbar-states-setting_the_determinate_state_in_code-vb
            Dim radCircularProgressBar As Telerik.Windows.Controls.RadCircularProgressBar = New Telerik.Windows.Controls.RadCircularProgressBar()
            radCircularProgressBar.Value = 0.75
            radCircularProgressBar.IsIndeterminate = False
            ' << radcircularprogressbar-states-setting_the_determinate_state_in_code-vb
        End Sub

        Private Sub SecondMethod()
            ' >> radcircularprogressbar-states-setting_the_indeterminate_state_in_code-vb
            Dim radCircularProgressBar As Telerik.Windows.Controls.RadCircularProgressBar = New Telerik.Windows.Controls.RadCircularProgressBar()
            radCircularProgressBar.IsIndeterminate = True
            ' << radcircularprogressbar-states-setting_the_indeterminate_state_in_code-vb
        End Sub

        Private Sub ThirdMethod()
            ' >> radcircularprogressbar-states-setting_the_indeterminateindicatorratio_in_code-vb
            Dim radCircularProgressBar As Telerik.Windows.Controls.RadCircularProgressBar = New Telerik.Windows.Controls.RadCircularProgressBar()
            radCircularProgressBar.IsIndeterminate = True
            radCircularProgressBar.IndeterminateIndicatorRatio = 0.75
            ' << radcircularprogressbar-states-setting_the_indeterminateindicatorratio_in_code-vb
        End Sub
    End Class
End Namespace
