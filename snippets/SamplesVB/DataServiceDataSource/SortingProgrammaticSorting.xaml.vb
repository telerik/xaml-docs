Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Data
Imports System.ComponentModel

Namespace WpfApplication.SamplesCS.DataServiceDataSource
    Public Partial Class SortingProgrammaticSorting
        Inherits Window
        Private customersDataSource As RadDataServiceDataSource = New RadDataServiceDataSource()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1()
            ' >> raddataservicedatasource-sorting-programmatic-sorting-block_1-vb

            Dim sd As SortDescriptor = New SortDescriptor()
            sd.Member = "ContactTitle"
            sd.SortDirection = ListSortDirection.Descending
            customersDataSource.SortDescriptors.Add(sd)
            ' << raddataservicedatasource-sorting-programmatic-sorting-block_1-vb
        End Sub
    End Class
End Namespace
