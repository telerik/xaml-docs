Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.RibbonView
    Public Partial Class FeaturesMouseSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radribbonview-features-mouse-support-block_3-vb
            AddHandler Me.radRibbonView.MouseWheel, New MouseWheelEventHandler(AddressOf radRibbonView_MouseWheel)
            ' << radribbonview-features-mouse-support-block_3-vb
        End Sub



        ' >> radribbonview-features-mouse-support-block_5-vb
        Private Sub radRibbonView_MouseWheel(sender As Object, e As MouseWheelEventArgs)
            Call MessageBox.Show("The mouse wheel has changed: " & e.Delta.ToString())
        End Sub
        ' << radribbonview-features-mouse-support-block_5-vb

    End Class
End Namespace
