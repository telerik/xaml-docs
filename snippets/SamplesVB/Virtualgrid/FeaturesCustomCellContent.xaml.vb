Imports System.Windows

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesCustomCellContent
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-features-custom-cell-content-block_2-vb
        Private Sub VirtualGrid_CellTemplateNeeded(sender As Object, e As Telerik.Windows.Controls.VirtualGrid.CellTemplateEventArgs)
            If e.ColumnIndex = 3 Then
                e.DataTemplate = TryCast(Resources("ImageTemplate"), DataTemplate)
            End If
        End Sub
        ' << radvirtualgrid-features-custom-cell-content-block_2-vb

    End Class
End Namespace
