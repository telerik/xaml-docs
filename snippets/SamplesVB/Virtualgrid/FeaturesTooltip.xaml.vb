Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesTooltip
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-features-tooltip-block_2-vb
        Public Class MyDataProvider
            Inherits DataProvider
            Public Sub New(source As IEnumerable)
                MyBase.New(source)
            End Sub
            Protected Overrides Sub OnCellToolTipNeeded(valueEventArgs As VirtualGridCellToolTipEventArgs)
                MyBase.OnCellToolTipNeeded(valueEventArgs)
                Dim columnIndex = valueEventArgs.ColumnIndex
                Dim rowIndex = valueEventArgs.RowIndex
                If columnIndex > -1 AndAlso rowIndex = -1 Then
                    valueEventArgs.Value = ItemProperties(columnIndex).Name & " Column:" & columnIndex.ToString()
                ElseIf columnIndex > -1 AndAlso rowIndex > -1 Then
                    valueEventArgs.Value = valueEventArgs.Value.ToString() & " Row:" & rowIndex.ToString() & "/Col:" & columnIndex.ToString()
                End If
            End Sub
        End Class
        ' << radvirtualgrid-features-tooltip-block_2-vb

        ' >> radvirtualgrid-features-tooltip-block_4-vb
        Private Sub virtualGrid_CellValueNeeded(sender As Object, e As CellValueEventArgs)
            e.Value = String.Format("{0}.{1}", e.RowIndex, e.ColumnIndex)
        End Sub
        ' << radvirtualgrid-features-tooltip-block_4-vb

        ' >> radvirtualgrid-features-tooltip-block_5-vb
        Private Sub virtualGrid_CellToolTipNeeded(sender As Object, e As VirtualGridCellToolTipEventArgs)
            e.Value = String.Format("ToolTip Row:{0},Col:{1}", e.RowIndex, e.ColumnIndex)
        End Sub
        ' << radvirtualgrid-features-tooltip-block_5-vb

    End Class
End Namespace
