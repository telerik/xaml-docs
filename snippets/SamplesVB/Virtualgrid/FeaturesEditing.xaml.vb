Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesEditing
        Inherits Window
        Private VirtualGrid As RadVirtualGrid = New RadVirtualGrid()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-features-editing-block_1-vb
        Private Sub VirtualGrid_EditorNeeded(sender As Object, e As EditorNeededEventArgs)
            Dim tb As TextBox = New TextBox()

            e.Editor = tb
            tb.Text = String.Format("{0}.{1}", e.RowIndex, e.ColumnIndex)
            e.EditorProperty = TextBox.TextProperty
        End Sub
        ' << radvirtualgrid-features-editing-block_1-vb

        ' >> radvirtualgrid-features-editing-block_2-vb
        Private Sub VirtualGrid_EditorValueChanged(sender As Object, e As CellValueEventArgs)

        End Sub
        ' << radvirtualgrid-features-editing-block_2-vb

        ' >> radvirtualgrid-features-editing-block_3-vb
        Private Sub VirtualGrid_CellEditEnded_1(sender As Object, e As CellEditEndedEventArgs)

        End Sub
        ' << radvirtualgrid-features-editing-block_3-vb

        ' >> radvirtualgrid-features-editing-block_4-vb
        Private Sub VirtualGrid_CellEditEnded(sender As Object, e As CellValueEventArgs)
            VirtualGrid.PushCellValue(e.RowIndex, e.ColumnIndex, e.Value)
        End Sub
        ' << radvirtualgrid-features-editing-block_4-vb

    End Class
End Namespace
