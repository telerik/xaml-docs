Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.DataServiceDataSource
    Public Class PageChangingEventArgs
        Inherits CancelEventArgs
        Public Property NewPageIndex As Integer
    End Class

    Public Partial Class PagingProgrammaticPaging
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddataservicedatasource-paging-programmatic-paging-example_1_the_ipagedcollectionview_interface-vb
        Public Interface IPagedCollectionView
            ReadOnly Property CanChangePage As Boolean
            ReadOnly Property IsPageChanging As Boolean
            ReadOnly Property ItemCount As Integer
            ReadOnly Property PageIndex As Integer
            Property PageSize As Integer
            ReadOnly Property TotalItemCount As Integer

            Event PageChanged As EventHandler(Of EventArgs)
            Event PageChanging As EventHandler(Of PageChangingEventArgs)

            Function MoveToFirstPage() As Boolean
            Function MoveToLastPage() As Boolean
            Function MoveToNextPage() As Boolean
            Function MoveToPage(pageIndex As Integer) As Boolean
            Function MoveToPreviousPage() As Boolean
        End Interface
        ' << raddataservicedatasource-paging-programmatic-paging-example_1_the_ipagedcollectionview_interface-vb

        ' >> raddataservicedatasource-paging-programmatic-paging-example_2_moving_to_the_last_page-vb
        Private Sub MoveToLastPage(dataSource As RadDataServiceDataSource)
            dataSource.DataView.MoveToLastPage()
        End Sub
        ' << raddataservicedatasource-paging-programmatic-paging-example_2_moving_to_the_last_page-vb
    End Class
End Namespace
