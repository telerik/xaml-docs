Imports System
Imports System.Collections.ObjectModel
Imports System.Linq.Expressions
Imports System.Windows
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsColumntypesExpressionColumn
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-columntypes-expression-column-example_4_set_expression_for_gridviewexpressioncolumn_in_code-vb
            Dim expression As Expression(Of Func(Of Product, Double)) = Function(prod) prod.UnitPrice * prod.UnitsInStock
            Dim column As GridViewExpressionColumn = Me.GridView.Columns.OfType(Of GridViewExpressionColumn)().First()
            column.Expression = expression
            ' << radgridview-columns-columntypes-expression-column-example_4_set_expression_for_gridviewexpressioncolumn_in_code-vb
        End Sub

        ' >> radgridview-columns-columntypes-expression-column-example_1_the_product_class-vb
        Public Class Product
            Public Property ProductID As Integer
            Public Property ProductName As String
            Public Property UnitPrice As Integer
            Public Property UnitsInStock As Integer
        End Class
        ' << radgridview-columns-columntypes-expression-column-example_1_the_product_class-vb

        ' >> radgridview-columns-columntypes-expression-column-example_2_the_viewmodel-vb
        Public Class MainViewModel
            Inherits ViewModelBase
            Private productsField As ObservableCollection(Of Product)

            Public ReadOnly Property Products As ObservableCollection(Of Product)
                Get
                    If productsField Is Nothing Then
                        productsField = New ObservableCollection(Of Product)()
                        For i = 1 To 5
                            productsField.Add(New Product() With {
                                .ProductID = i,
                                .ProductName = "Product " & i.ToString(),
                                .UnitPrice = i * 10,
                                .UnitsInStock = i
                            })
                        Next
                    End If

                    Return productsField
                End Get
            End Property
        End Class
        ' << radgridview-columns-columntypes-expression-column-example_2_the_viewmodel-vb


    End Class
End Namespace
