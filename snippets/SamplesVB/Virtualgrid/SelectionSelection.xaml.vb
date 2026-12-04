Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class SelectionSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-selection-selection-block_1-vb
        Private Sub VirtualGrid_SelectedCellsChanging(sender As Object, e As VirtualGridSelectedCellsChangingEventArgs)

        End Sub
        ' << radvirtualgrid-selection-selection-block_1-vb

        ' >> radvirtualgrid-selection-selection-block_2-vb
        Private Sub VirtualGrid_SelectedCellsChanged(sender As Object, e As VirtualGridSelectedCellsChangedEventArgs)

        End Sub
        ' << radvirtualgrid-selection-selection-block_2-vb

        ' >> radvirtualgrid-selection-selection-block_3-vb
        Private Sub VirtualGrid_SelectionChanged(sender As Object, e As SelectionChangedEventArgs)

        End Sub
        ' << radvirtualgrid-selection-selection-block_3-vb

    End Class
End Namespace
