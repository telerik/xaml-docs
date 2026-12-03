Imports System
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesRadlegendSupport
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview-features-radlegend-support-example_6_setting_the_seriesprovider_source-vb
            Me.seriesProvider.Source = GetData()
            ' << radchartview-features-radlegend-support-example_6_setting_the_seriesprovider_source-vb
        End Sub

        ' >> radchartview-features-radlegend-support-example_4_defining_the_models-vb
        Public Class SeriesInfo
            Public Property SeriesName As String
            Public Property Items As ObservableCollection(Of PlotInfo)
        End Class

        Public Class PlotInfo
            Public Property Value As Double
            Public Property Category As String
        End Class
        ' << radchartview-features-radlegend-support-example_4_defining_the_models-vb

        ' >> radchartview-features-radlegend-support-example_5_populating_with_data-vb
        Private Shared r As Random = New Random()
        Private Function GetData() As ObservableCollection(Of SeriesInfo)
            Dim source = New ObservableCollection(Of SeriesInfo)()
            For i = 0 To 4
                Dim seriesInfo = New SeriesInfo() With {
                    .SeriesName = "Series " & i.ToString(),
                    .Items = New ObservableCollection(Of PlotInfo)()
                }
                For k = 0 To 9
                    seriesInfo.Items.Add(New PlotInfo() With {
                        .Category = "C" & k.ToString(),
                        .Value = r.Next(100, 300)
                    })
                Next
                source.Add(seriesInfo)
            Next

            Return source
        End Function
        ' << radchartview-features-radlegend-support-example_5_populating_with_data-vb


    End Class
End Namespace
