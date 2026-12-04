Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.ChartView
Imports WpfApplication.SamplesCS.ChartView.SeriesCartesianchartSeriesBarSeriesErrorbarseries

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesCartesianchartSeriesBarSeriesErrorbarseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-series-cartesianchart-series-bar-series-errorbarseries-defining_the_model-vb
        Public Class ErrorBarInfo
            Public Property Category As String
            Public Property Low As Double
            Public Property High As Double
            Public Property Value As Double
        End Class
        ' << radchartview-series-cartesianchart-series-bar-series-errorbarseries-defining_the_model-vb


    End Class

    Friend Class WrapperClassUserControl
        Friend Class MyUserControl
            Inherits UserControl
            Private errorBarSeries As BarSeries
            ' >> radchartview-series-cartesianchart-series-bar-series-errorbarseries-populating_the_data-vb
            Public Sub New()
                Dim source = New ObservableCollection(Of ErrorBarInfo)() From {
    New ErrorBarInfo() With {
            .Category = "C1",
            .Low = 5,
            .High = 30,
            .Value = 13
        },
    New ErrorBarInfo() With {
            .Category = "C2",
            .Low = 10,
            .High = 40,
            .Value = 16
        },
    New ErrorBarInfo() With {
            .Category = "C3",
            .Low = 15,
            .High = 35,
            .Value = 27
        },
    New ErrorBarInfo() With {
            .Category = "C4",
            .Low = 5,
            .High = 25,
            .Value = 15
        },
    New ErrorBarInfo() With {
            .Category = "C5",
            .Low = 10,
            .High = 40,
            .Value = 19
        },
    New ErrorBarInfo() With {
            .Category = "C6",
            .Low = 9,
            .High = 35,
            .Value = 25
        },
    New ErrorBarInfo() With {
            .Category = "C7",
            .Low = 5,
            .High = 25,
            .Value = 12
        },
    New ErrorBarInfo() With {
            .Category = "C8",
            .Low = 7,
            .High = 30,
            .Value = 21
        }
}
                errorBarSeries.ItemsSource = source
            End Sub
            ' << radchartview-series-cartesianchart-series-bar-series-errorbarseries-populating_the_data-vb
        End Class
    End Class

End Namespace
