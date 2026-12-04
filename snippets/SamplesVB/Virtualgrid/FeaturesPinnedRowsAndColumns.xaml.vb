Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesPinnedRowsAndColumns
        Inherits Window
        Private virtualGrid As RadVirtualGrid = New RadVirtualGrid()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1()
            ' >> radvirtualgrid-features-pinned-rows-and-columns-block_1-vb
            virtualGrid.PinRowTop(1)
            ' << radvirtualgrid-features-pinned-rows-and-columns-block_1-vb
        End Sub

        Private Sub Block2()
            ' >> radvirtualgrid-features-pinned-rows-and-columns-block_2-vb
            virtualGrid.PinRowBottom(1)
            ' << radvirtualgrid-features-pinned-rows-and-columns-block_2-vb
        End Sub

        Private Sub Block3()
            ' >> radvirtualgrid-features-pinned-rows-and-columns-block_3-vb
            virtualGrid.PinColumnLeft(1)
            ' << radvirtualgrid-features-pinned-rows-and-columns-block_3-vb
        End Sub

        Private Sub Block4()
            ' >> radvirtualgrid-features-pinned-rows-and-columns-block_4-vb
            virtualGrid.PinColumnRight(1)
            ' << radvirtualgrid-features-pinned-rows-and-columns-block_4-vb
        End Sub

        Private Sub Block5()
            ' >> radvirtualgrid-features-pinned-rows-and-columns-block_5-vb
            virtualGrid.UnpinRow(1)
            virtualGrid.UnpinColumn(1)
            ' << radvirtualgrid-features-pinned-rows-and-columns-block_5-vb
        End Sub

    End Class
End Namespace
