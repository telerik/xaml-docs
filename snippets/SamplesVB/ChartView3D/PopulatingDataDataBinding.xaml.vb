Imports Telerik.Windows.Controls.ChartView
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class PopulatingDataDataBinding
        Inherits Window
        Private chartSeries3D As BarSeries3D
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview3d-populating-data-data-binding-example_1_using_propertynamedatapointbinding-vb
            chartSeries3D.XValueBinding = New PropertyNameDataPointBinding("MyXValue")
            ' << radchartview3d-populating-data-data-binding-example_1_using_propertynamedatapointbinding-vb

            ' >> radchartview3d-populating-data-data-binding-example_3_using_genericdatapointbinding-vb
            chartSeries3D.XValueBinding = New GenericDataPointBinding(Of MyBusinessObject, Double)() With {
                .ValueSelector = Function(item) item.XValue
            }
            ' << radchartview3d-populating-data-data-binding-example_3_using_genericdatapointbinding-vb

            ' >> radchartview3d-populating-data-data-binding-step_3_create_a_new_collection_and_assing_it_to_the_datacontext_of_the_chart-vb
            Dim source = New ObservableCollection(Of MyBusinessObject)()
            source.Add(New MyBusinessObject() With {
                .XValue = 1,
                .YValue = "C1",
                .ZValue = 33
            })
            source.Add(New MyBusinessObject() With {
                .XValue = 2.23,
                .YValue = "C2",
                .ZValue = 44
            })
            source.Add(New MyBusinessObject() With {
                .XValue = 3,
                .YValue = "C3",
                .ZValue = 40
            })
            source.Add(New MyBusinessObject() With {
                .XValue = 4,
                .YValue = "C4",
                .ZValue = 33
            })
            source.Add(New MyBusinessObject() With {
                .XValue = 4.5,
                .YValue = "C2",
                .ZValue = 23
            })

            Me.chart.DataContext = source
            ' << radchartview3d-populating-data-data-binding-step_3_create_a_new_collection_and_assing_it_to_the_datacontext_of_the_chart-vb
        End Sub



        ' >> radchartview3d-populating-data-data-binding-step_1_create_the_business_object_for_the_data_point-vb
        Public Class MyBusinessObject
            Public Property XValue As Double
            Public Property YValue As String
            Public Property ZValue As Double
        End Class
        ' << radchartview3d-populating-data-data-binding-step_1_create_the_business_object_for_the_data_point-vb


    End Class
End Namespace
