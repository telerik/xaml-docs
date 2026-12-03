Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class SelectionProgrammaticSelection
        Inherits Window
        Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1()
            ' >> radvirtualgrid-selection-programmatic-selection-block_1-vb
            VirtualGrid.SelectCellRegion(New Telerik.Windows.Controls.VirtualGrid.CellRegion(1, 1, 2, 5))
            ' << radvirtualgrid-selection-programmatic-selection-block_1-vb
        End Sub

        Private Sub Block2()
            ' >> radvirtualgrid-selection-programmatic-selection-block_2-vb
            VirtualGrid.SelectedIndex = 1
            ' << radvirtualgrid-selection-programmatic-selection-block_2-vb
        End Sub

    End Class
End Namespace
