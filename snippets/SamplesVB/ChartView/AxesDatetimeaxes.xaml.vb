Imports System
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.ChartView

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class MainPage
        Inherits Window
        ' >> radchartview-axes-datetimeaxes-example_2_setting_the_binding_in_code_behind-vb
        Public Sub New()
            Me.InitializeComponent()
            Dim lastDate = Date.Now
            Dim lastVal = New Double() {25, 50, 45, 16, 45}

            Dim dataSouce As List(Of ChartDataObject) = New List(Of ChartDataObject)()
            Dim i = 0

            While i < 5
                Dim obj As ChartDataObject = New ChartDataObject With {
                    .[Date] = lastDate.AddMonths(1),
                    .Value = lastVal(i)
                }
                dataSouce.Add(obj)
                lastDate = obj.Date
                Threading.Interlocked.Increment(i)
            End While
            Dim series = CType(Me.chart.Series(0), LineSeries)
            series.CategoryBinding = New PropertyNameDataPointBinding() With {
                .PropertyName = "Date"
            }
            series.ValueBinding = New PropertyNameDataPointBinding() With {
                .PropertyName = "Value"
            }

            series.ItemsSource = dataSouce
        End Sub
        ' << radchartview-axes-datetimeaxes-example_2_setting_the_binding_in_code_behind-vb

        ' >> radchartview-axes-datetimeaxes-example_3_creating_the_businesses_object-vb
        Public Class ChartDataObject
            Public Property [Date] As Date
            Public Property Value As Double
        End Class
        ' << radchartview-axes-datetimeaxes-example_3_creating_the_businesses_object-vb
    End Class
End Namespace
