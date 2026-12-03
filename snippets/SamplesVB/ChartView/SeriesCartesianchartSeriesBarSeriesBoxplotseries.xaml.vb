Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.ChartView
Imports WpfApplication.SamplesCS.ChartView.SeriesCartesianchartSeriesBarSeriesBoxplotseries

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class SeriesCartesianchartSeriesBarSeriesBoxplotseries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview-series-cartesianchart-series-bar-series-boxplotseries-example_2_defining_the_model-vb
        Public Class BoxPlotInfo
            Public Property Category As String
            Public Property Min As Double
            Public Property Max As Double
            Public Property Q1Value As Double
            Public Property Q3Value As Double
            Public Property Median As Double
        End Class
        ' << radchartview-series-cartesianchart-series-bar-series-boxplotseries-example_2_defining_the_model-vb


    End Class

    Friend Class CustomUserControl
        Inherits UserControl
        Private boxPlotSeries As BoxPlotSeries
        ' >> radchartview-series-cartesianchart-series-bar-series-boxplotseries-example_3_populating_the_data-vb
        Public Sub New()

            Dim source = New ObservableCollection(Of BoxPlotInfo)() From {
    New BoxPlotInfo() With {
        .Category = "C1",
        .Min = 5,
        .Max = 30,
        .Q1Value = 10,
        .Q3Value = 15,
        .Median = 13
    },
    New BoxPlotInfo() With {
        .Category = "C2",
        .Min = 10,
        .Max = 40,
        .Q1Value = 15,
        .Q3Value = 20,
        .Median = 16
    },
    New BoxPlotInfo() With {
        .Category = "C3",
        .Min = 15,
        .Max = 35,
        .Q1Value = 20,
        .Q3Value = 30,
        .Median = 27
    },
    New BoxPlotInfo() With {
        .Category = "C4",
        .Min = 5,
        .Max = 25,
        .Q1Value = 10,
        .Q3Value = 18,
        .Median = 15
    },
    New BoxPlotInfo() With {
        .Category = "C5",
        .Min = 10,
        .Max = 40,
        .Q1Value = 15,
        .Q3Value = 20,
        .Median = 19
    },
    New BoxPlotInfo() With {
        .Category = "C6",
        .Min = 9,
        .Max = 35,
        .Q1Value = 20,
        .Q3Value = 30,
        .Median = 25
    },
    New BoxPlotInfo() With {
        .Category = "C7",
        .Min = 5,
        .Max = 25,
        .Q1Value = 10,
        .Q3Value = 15,
        .Median = 12
    },
    New BoxPlotInfo() With {
        .Category = "C8",
        .Min = 7,
        .Max = 30,
        .Q1Value = 15,
        .Q3Value = 25,
        .Median = 21
    }
}
            boxPlotSeries.ItemsSource = source
        End Sub
        ' << radchartview-series-cartesianchart-series-bar-series-boxplotseries-example_3_populating_the_data-vb
    End Class

End Namespace
