Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class SortingSortingWithDataprovider
        Inherits Window
        Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1()
            ' >> radvirtualgrid-sorting-sorting-with-dataprovider-block_1-vb
            Dim sortDescriptor = VirtualGrid.GetSortDescriptorForColumn(0)
            ' << radvirtualgrid-sorting-sorting-with-dataprovider-block_1-vb
        End Sub

        Private Sub Block2()
            ' >> radvirtualgrid-sorting-sorting-with-dataprovider-block_2-vb
            Dim sortDescriptor = VirtualGrid.GetSortDescriptorForColumn(0)
            sortDescriptor.SortDirection = ComponentModel.ListSortDirection.Ascending
            ' << radvirtualgrid-sorting-sorting-with-dataprovider-block_2-vb
        End Sub

    End Class
End Namespace
