Imports System.Windows

Namespace WpfApplication.SamplesCS.TabControl
    Public Partial Class FeaturesKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtabcontrol-features-keyboard-support-block_3-vb
        Private Sub tabControl_KeyDown(sender As Object, e As System.Windows.Input.KeyEventArgs)
            Call MessageBox.Show("The pressed key is: " & e.Key.ToString())
        End Sub
        Private Sub tabControl_KeyUp(sender As Object, e As System.Windows.Input.KeyEventArgs)
            Call MessageBox.Show("The released key is: " & e.Key.ToString())
        End Sub
        ' << radtabcontrol-features-keyboard-support-block_3-vb

    End Class
End Namespace
