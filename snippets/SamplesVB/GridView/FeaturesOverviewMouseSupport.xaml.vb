Imports System.Windows
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class FeaturesOverviewMouseSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-features-overview-mouse-support-block_3-vb
            Me.radGridView.AddHandler(MouseWheelEvent, New MouseWheelEventHandler(AddressOf radGridView_MouseWheel), True)
            ' << radgridview-features-overview-mouse-support-block_3-vb
        End Sub

        ' >> radgridview-features-overview-mouse-support-block_2-vb
        Private Sub radGridView_MouseWheel(sender As Object, e As MouseWheelEventArgs)
            Call MessageBox.Show("The mouse wheel has changed: " & e.Delta.ToString())
        End Sub
        ' << radgridview-features-overview-mouse-support-block_2-vb
    End Class
End Namespace
