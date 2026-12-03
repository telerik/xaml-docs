Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Linq
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class FeaturesCopying
        Inherits Window
        Private clubsSource As IEnumerable(Of Club) = Club.GetClubs()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-features-copying-block_1-vb
        Private Sub VirtualGrid_Copying(sender As Object, e As VirtualGridClipboardEventArgs)
            e.Cancel = True
        End Sub
        ' << radvirtualgrid-features-copying-block_1-vb

        ' >> radvirtualgrid-features-copying-block_2-vb
        Private Sub VirtualGrid_CopyingCellClipboardContent(sender As Object, e As VirtualGridCellClipboardEventArgs)
            If e.Cell.ColumnIndex = 0 Then
                Dim item = clubsSource.ElementAt(e.Cell.RowIndex)
                e.Value = String.Format("{0} {1}", item.Name, item.StadiumCapacity)
            End If
        End Sub
        ' << radvirtualgrid-features-copying-block_2-vb

    End Class
End Namespace
