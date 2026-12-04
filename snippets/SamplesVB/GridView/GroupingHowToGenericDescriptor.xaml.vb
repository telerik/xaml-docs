Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GroupingHowToGenericDescriptor
        Inherits Window
        Public Class Product
            Public Property ProductName As String
        End Class

        Public Class OrderDetail
            Public Property Product As Product
        End Class

        Public Class Order
            Public Property Details As List(Of OrderDetail)
        End Class

        Public Class Employee
            Public Property Orders As List(Of Order)
        End Class

        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-grouping-how-to-generic-descriptor-example_1_create_a_generic_groupdescriptor_t-vb
            Dim descriptor = New GroupDescriptor(Of Employee, Integer, Integer) With {
    .GroupingExpression = Function(e) e.Orders.Where(Function(o) o.Details.Any(Function(d) d.Product.ProductName.Contains("Syrup"))).Count(),
    .SortDirection = ListSortDirection.Ascending
}
            ' << radgridview-grouping-how-to-generic-descriptor-example_1_create_a_generic_groupdescriptor_t-vb
        End Sub
    End Class
End Namespace
