Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.DataServiceDataSource
    Public Partial Class FilteringProgrammaticFiltering
        Inherits Window
        Private radDataServiceDataSource As RadDataServiceDataSource = New RadDataServiceDataSource()

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Block1()
            ' >> raddataservicedatasource-filtering-programmatic-filtering-block_1-vb

            Dim fd As FilterDescriptor = New FilterDescriptor("PostalCode", FilterOperator.IsEqualTo, 1010)
            radDataServiceDataSource.FilterDescriptors.Add(fd)
            ' << raddataservicedatasource-filtering-programmatic-filtering-block_1-vb
        End Sub

        Private Sub Block2()
            ' >> raddataservicedatasource-filtering-programmatic-filtering-block_2-vb

            Dim cfd As CompositeFilterDescriptor = New CompositeFilterDescriptor()
            cfd.LogicalOperator = FilterCompositionLogicalOperator.Or
            Dim f1 As FilterDescriptor = New FilterDescriptor("City", FilterOperator.IsEqualTo, "Berlin")
            cfd.FilterDescriptors.Add(f1)
            Dim f2 As FilterDescriptor = New FilterDescriptor("City", FilterOperator.IsEqualTo, "Madrid")
            cfd.FilterDescriptors.Add(f2)
            radDataServiceDataSource.FilterDescriptors.Add(cfd)
            ' << raddataservicedatasource-filtering-programmatic-filtering-block_2-vb
        End Sub
    End Class
End Namespace
