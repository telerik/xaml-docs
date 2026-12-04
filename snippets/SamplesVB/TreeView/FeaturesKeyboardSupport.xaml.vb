Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.TreeView
    Public Partial Class FeaturesKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtreeview-features-keyboard-support-block_3-vb
        Private Sub radTreeView_KeyDown(sender As Object, e As KeyEventArgs)
            Call MessageBox.Show("The pressed key is: " & e.Key.ToString())
        End Sub
        Private Sub radTreeView_KeyUp(sender As Object, e As KeyEventArgs)
            Call MessageBox.Show("The released key is: " & e.Key.ToString())
        End Sub
        ' << radtreeview-features-keyboard-support-block_3-vb

    End Class
End Namespace
