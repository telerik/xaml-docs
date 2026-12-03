Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.CircularProgressBar
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radcircularprogressbar-getting-started-defining_radcircularprogressbar_in_code-vb
            Dim radCircularProgressBar As RadCircularProgressBar = New RadCircularProgressBar()
            radCircularProgressBar.Value = 0.75
            ' << radcircularprogressbar-getting-started-defining_radcircularprogressbar_in_code-vb
        End Sub


    End Class
End Namespace
