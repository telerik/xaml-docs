Imports System.Windows

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesHeaders
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-features-headers-block_1-vb
        Private Sub VirtualGrid_HeaderSizeNeeded(sender As Object, e As Telerik.Windows.Controls.VirtualGrid.HeaderSizeEventArgs)
            If e.HeaderOrientation = Telerik.Windows.Controls.VirtualGrid.VirtualGridOrientation.Horizontal Then
                If e.Index Mod 2 = 0 Then
                    e.SizeUnit = Telerik.Windows.Controls.VirtualGrid.HeaderSizeUnit.Star
                Else
                    e.Size = 130
                End If
            End If
        End Sub
        ' << radvirtualgrid-features-headers-block_1-vb

    End Class
End Namespace
