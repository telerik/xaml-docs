Imports System
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ChartView
Imports Telerik.Documents.Model.Drawing.Charts

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class PopulatingWithDataSeriesDatabinding
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()

        End Sub

        ' >> radchartview-populating-with-data-series-databinding-example_1_creating_viewmodel_class-vb
        Public Class Product
            Public Property Name As String
            Public Property QuantitySold As Integer
        End Class
        Public Class ViewModel
            Public Property Data As ObservableCollection(Of Product)
            Private rnd As Random = New Random()
            Public Sub New()
                Data = New ObservableCollection(Of Product)()
                GetData()
            End Sub
            Private Sub GetData()
                For i = 0 To 9
                    Dim product As Product = New Product()
                    product.Name = "Product " & i.ToString()
                    product.QuantitySold = rnd.Next(10, 99)
                    Data.Add(product)
                Next
            End Sub
        End Class
        ' << radchartview-populating-with-data-series-databinding-example_1_creating_viewmodel_class-vb

        ' >> radchartview-populating-with-data-series-databinding-example_2_specifying_datacontext_of_the_mainwindow-vb
        Public Sub SetDataContext()
            DataContext = New ViewModel()
        End Sub
        ' << radchartview-populating-with-data-series-databinding-example_2_specifying_datacontext_of_the_mainwindow-vb

        Friend Class WraperClass
            Private barSeries As Telerik.Windows.Controls.ChartView.BarSeries

            ' >> radchartview-populating-with-data-series-databinding-example_4_binding_barseries_to_primitive_types-vb
            Public Sub SetItemsSource()
                barSeries.ItemsSource = New Double() {20, 30, 50, 10, 60, 40, 20, 80}
            End Sub
            ' << radchartview-populating-with-data-series-databinding-example_4_binding_barseries_to_primitive_types-vb
        End Class




        Friend Class WrapperClass
            ' >> radchartview-populating-with-data-series-databinding-example_8_creating_product_class-vb
            Public Class Product
                Inherits ViewModelBase
                Public Property Name As String
                Private _quantitySold As Integer

                Public Property QuantitySold As Integer
                    Get
                        Return _quantitySold
                    End Get
                    Set(value As Integer)
                        _quantitySold = value
                        OnPropertyChanged("QuantitySold")
                    End Set
                End Property
            End Class
            ' << radchartview-populating-with-data-series-databinding-example_8_creating_product_class-vb
        End Class


    End Class

    Friend Class Wrapper
        Private barSeries As Telerik.Windows.Controls.ChartView.BarSeries

        Public Sub New()
            ' >> radchartview-populating-with-data-series-databinding-example_6_binding_barseries_in_code_behind-vb
            Dim dataSource As List(Of Product) = New List(Of Product)()
            dataSource.Add(New Product() With {
                .Name = "Product 1",
                .QuantitySold = 5
            })
            dataSource.Add(New Product() With {
                .Name = "Product 2",
                .QuantitySold = 50
            })
            dataSource.Add(New Product() With {
                .Name = "Product 3",
                .QuantitySold = 8
            })
            barSeries.CategoryBinding = New PropertyNameDataPointBinding() With {
                .PropertyName = "Name"
            }
            barSeries.ValueBinding = New GenericDataPointBinding(Of Product, Double)() With {
                .ValueSelector = Function(product) product.QuantitySold
            }
            barSeries.ItemsSource = dataSource
            ' << radchartview-populating-with-data-series-databinding-example_6_binding_barseries_in_code_behind-vb

            ' >> radchartview-populating-with-data-series-databinding-example_7_binding_barseries_to_observablecollection-vb
            Dim products As ObservableCollection(Of Product) = New ObservableCollection(Of Product)()
            ' fill collection
            barSeries.CategoryBinding = New PropertyNameDataPointBinding() With {
                .PropertyName = "Name"
            }
            barSeries.ValueBinding = New GenericDataPointBinding(Of Product, Double)() With {
                .ValueSelector = Function(product) product.QuantitySold
            }
            barSeries.ItemsSource = products
            ' << radchartview-populating-with-data-series-databinding-example_7_binding_barseries_to_observablecollection-vb
        End Sub
        ' >> radchartview-populating-with-data-series-databinding-example_5_creating_product_class-vb
        Public Class Product
            Public Property Name As String
            Public Property QuantitySold As Double
        End Class
        ' << radchartview-populating-with-data-series-databinding-example_5_creating_product_class-vb
    End Class

    Friend Class Wrapper1

    End Class


End Namespace
