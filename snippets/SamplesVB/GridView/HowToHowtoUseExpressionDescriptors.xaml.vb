Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Class OrderDetails
        Private _Product As WpfApplication.SamplesCS.GridView.Product
        Public Property UnitPrice As Double
        Public Property Quantity As Integer

        Public Property Product As Product
            Get
                Return _Product
            End Get
            Friend Set(value As Product)
                _Product = value
            End Set
        End Property
    End Class

    Public Class Order
        Private _CustomerID As Object
        Public Property Details As List(Of OrderDetails)
        Public Property Product As Product

        Public Property CustomerID As Object
            Get
                Return _CustomerID
            End Get
            Friend Set(value As Object)
                _CustomerID = value
            End Set
        End Property
    End Class

    Public Class Product
        Public Property ProductName As String
    End Class

    Public Partial Class HowToHowtoUseExpressionDescriptors
        Inherits Window
        Public Class Employee
            Public Property Orders As List(Of Order)
        End Class

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-how-to-howto-use-expression-descriptors-example_1_create_a_generic_sortdescriptor_t-vb
            Dim descriptor = New SortDescriptor(Of Employee, Double) With {
    .SortingExpression = Function(e) e.Orders.SelectMany(Function(o) o.Details).Sum(Function(d) d.UnitPrice * d.Quantity),
    .SortDirection = ListSortDirection.Descending
}
            ' << radgridview-how-to-howto-use-expression-descriptors-example_1_create_a_generic_sortdescriptor_t-vb



        End Sub

        Public Sub DummyMethod1()
            ' >> radgridview-how-to-howto-use-expression-descriptors-example_2_create_a_generic_groupdescriptor_t-vb
            Dim descriptor = New GroupDescriptor(Of Employee, Integer, Integer) With {
    .GroupingExpression = Function(e) e.Orders.Where(Function(o) o.Details.Any(Function(d) d.Product.ProductName.Contains("Syrup"))).Count(),
    .SortDirection = ListSortDirection.Ascending
}
            ' << radgridview-how-to-howto-use-expression-descriptors-example_2_create_a_generic_groupdescriptor_t-vb
        End Sub

        Public Sub DummyMethod2()
            Dim prospects = New List(Of Employee)()
            ' >> radgridview-how-to-howto-use-expression-descriptors-example_3_create_a_generic_filterdescriptor_t-vb
            Dim descriptor = New FilterDescriptor(Of Employee) With {
                .FilteringExpression = Function(e) prospects.Contains(e)
            }
            ' << radgridview-how-to-howto-use-expression-descriptors-example_3_create_a_generic_filterdescriptor_t-vb
        End Sub
    End Class
End Namespace
