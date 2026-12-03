Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesOverviewKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-features-overview-keyboard-support-implementation_of_keyup_and_keydown_events-vb
        Private Sub radGridView_KeyDown(sender As Object, e As KeyEventArgs)
            Call MessageBox.Show("The pressed key is: " & e.Key.ToString())
        End Sub
        Private Sub radGridView_KeyUp(sender As Object, e As KeyEventArgs)
            Call MessageBox.Show("The released key is: " & e.Key.ToString())
        End Sub
        ' << radgridview-features-overview-keyboard-support-implementation_of_keyup_and_keydown_events-vb
    End Class
End Namespace
