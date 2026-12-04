Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesChartseriesprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-features-chartseriesprovider-example_4_the_chart_s_view_models_set_up-vb
        Public Class DataItem
            Public Property Category As String

            Public Property Value As Double
        End Class

        Public Class SeriesViewModel
            Public Property Items As ObservableCollection(Of DataItem)
        End Class

        Public Class MainViewModel
            Public Property Data As ObservableCollection(Of SeriesViewModel)

            Public Sub New()
                Data = New ObservableCollection(Of SeriesViewModel)() From {
                           New SeriesViewModel() With {
                                   .Items = New ObservableCollection(Of DataItem)() From {
            New DataItem() With {
             .Category = "A",
             .Value = 5
         },
            New DataItem() With {
             .Category = "B",
             .Value = 7
         },
            New DataItem() With {
             .Category = "C",
             .Value = 6
         },
            New DataItem() With {
             .Category = "D",
             .Value = 8
         }
        }
    },
                           New SeriesViewModel() With {
                                   .Items = New ObservableCollection(Of DataItem)() From {
            New DataItem() With {
             .Category = "A",
             .Value = 15
         },
            New DataItem() With {
             .Category = "B",
             .Value = 18
         },
            New DataItem() With {
             .Category = "C",
             .Value = 19
         },
            New DataItem() With {
             .Category = "D",
             .Value = 23
         }
        }
    },
                           New SeriesViewModel() With {
                                   .Items = New ObservableCollection(Of DataItem)() From {
            New DataItem() With {
             .Category = "A",
             .Value = 21
         },
            New DataItem() With {
             .Category = "B",
             .Value = 25
         },
            New DataItem() With {
             .Category = "C",
             .Value = 26
         },
            New DataItem() With {
             .Category = "D",
             .Value = 25
         }
        }
    }
}
            End Sub
        End Class
        ' << radchartview-features-chartseriesprovider-example_4_the_chart_s_view_models_set_up-vb
    End Class
End Namespace
