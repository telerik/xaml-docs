Imports System.Windows
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesInsertAndRemoveData
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-features-insert-and-remove-data-block_1-vb
        Private Sub VirtualGrid_Deleting(sender As Object, e As VirtualGridDeletingEventArgs)
        End Sub
        ' << radvirtualgrid-features-insert-and-remove-data-block_1-vb

        ' >> radvirtualgrid-features-insert-and-remove-data-block_2-vb
        Private Sub VirtualGrid_Deleted(sender As Object, e As VirtualGridDeletedEventArgs)
        End Sub
        ' << radvirtualgrid-features-insert-and-remove-data-block_2-vb

    End Class
End Namespace
