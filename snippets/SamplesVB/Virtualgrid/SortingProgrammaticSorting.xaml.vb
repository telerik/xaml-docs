Imports System.Windows
Imports System.Collections.Generic
Imports System.Linq
Imports Telerik.Windows.Data
Imports Telerik.Windows.Controls.VirtualGrid

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class SortingProgrammaticSorting
        Inherits Window
        Private clubsSource As IEnumerable(Of Club) = Club.GetClubs()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-sorting-programmatic-sorting-block_1-vb
        Private Sub VirtualGrid_DataMemberNeeded(sender As Object, e As DataMemberEventArgs)
            If e.ColumnIndex = 0 Then
                e.IsSortable = True
                e.DataType = GetType(String)
                e.MemberName = "Name"
            End If
        End Sub
        ' << radvirtualgrid-sorting-programmatic-sorting-block_1-vb

        ' >> radvirtualgrid-sorting-programmatic-sorting-block_2-vb
        Private Sub VirtualGrid_SortDescriptorPreparing(sender As Object, e As SortingEventArgs)
            If e.ColumnIndex = 0 Then
                e.Cancel = True
            End If
        End Sub
        ' << radvirtualgrid-sorting-programmatic-sorting-block_2-vb

        ' >> radvirtualgrid-sorting-programmatic-sorting-block_3-vb
        Private Sub VirtualGrid_SortDescriptorPrepared(sender As Object, e As SortedEventArgs)
            Dim sortDescriptorCollection As SortDescriptorCollection = New SortDescriptorCollection()
            sortDescriptorCollection.Add(e.ColumnSortDescriptor)

            Queryable.AsQueryable(clubsSource).Sort(sortDescriptorCollection)
        End Sub
        ' << radvirtualgrid-sorting-programmatic-sorting-block_3-vb

    End Class
End Namespace
