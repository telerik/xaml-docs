Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesPanesActivationMode
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddocking-features-panes-activation-mode-example_2_activate_panes-vb
        Private Sub Button_Click(sender As Object, e As RoutedEventArgs)
            Me.Pane3.IsActive = True
        End Sub
        ' << raddocking-features-panes-activation-mode-example_2_activate_panes-vb
    End Class
End Namespace
