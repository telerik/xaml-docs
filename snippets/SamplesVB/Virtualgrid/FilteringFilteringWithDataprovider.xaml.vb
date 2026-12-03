Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FilteringFilteringWithDataprovider
        Inherits Window
        Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1()
            ' >> radvirtualgrid-filtering-filtering-with-dataprovider-block_1-vb
            Dim descriptor = VirtualGrid.GetFilterDescriptorForColumn(0)
            ' << radvirtualgrid-filtering-filtering-with-dataprovider-block_1-vb
        End Sub

        Private Sub Block2()
            ' >> radvirtualgrid-filtering-filtering-with-dataprovider-block_2-vb
            Dim distinctFilter = VirtualGrid.GetFilterDescriptorForColumn(0).DistinctFilter
            distinctFilter.AddDistinctValue("Liverpool")
            distinctFilter.AddDistinctValue("Chelsea")
            ' << radvirtualgrid-filtering-filtering-with-dataprovider-block_2-vb
        End Sub

    End Class
End Namespace
