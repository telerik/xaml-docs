Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesKeyboardSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radribbonview-features-keyboard-support-block_6-vb
        Private Sub KeyTipActivation_Activated(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Call MessageBox.Show("The key tip of the " & TryCast(e.OriginalSource, RadRibbonButton).Text.ToString() & "was activated.")
        End Sub
        Private Sub HomeButton1_Click(sender As Object, e As RoutedEventArgs)
            Call MessageBox.Show(TryCast(sender, RadRibbonButton).Text.ToString() & "was clicked.")
        End Sub
        ' << radribbonview-features-keyboard-support-block_6-vb

    End Class
End Namespace
