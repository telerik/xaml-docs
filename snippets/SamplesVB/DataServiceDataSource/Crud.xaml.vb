Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DataServiceDataSource
    Public Partial Class Crud
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private ReadOnly Property CustomersDataSourceProp As RadDataServiceDataSource
            Get
                Return Me.customersDataSource
            End Get
        End Property

        ' >> raddataservicedatasource-crud-example_2_submit_the_changes_in_the_view-vb
        Private Sub SubmitButton_Click(sender As Object, e As RoutedEventArgs)
            CustomersDataSourceProp.SubmitChanges()
        End Sub
        ' << raddataservicedatasource-crud-example_2_submit_the_changes_in_the_view-vb

        ' >> raddataservicedatasource-crud-example_3_submit_the_changes_in_the_view-vb
        Private Sub RejectButton_Click(sender As Object, e As RoutedEventArgs)
            CustomersDataSourceProp.RejectChanges()
        End Sub
        ' << raddataservicedatasource-crud-example_3_submit_the_changes_in_the_view-vb
    End Class
End Namespace
