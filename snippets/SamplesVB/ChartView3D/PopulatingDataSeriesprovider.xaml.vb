Imports Telerik.Windows.Controls.ChartView
Imports System.Windows
Imports System
Imports System.Globalization
Imports System.Windows.Media.Media3D
Imports System.Windows.Media
Imports System.Collections.ObjectModel
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class PopulatingDataSeriesprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview3d-populating-data-seriesprovider-block_3-vb
        Public Class SeriesViewModel3D
            Public Property SeriesType As Type ' this can be typeof(PointSeries3D), typeof(BarSeries3D), etc.).
            'other properties here
        End Class
        ' << radchartview3d-populating-data-seriesprovider-block_3-vb

        Friend Class WrapperClass
            ' >> radchartview3d-populating-data-seriesprovider-block_5-vb
            Public Class SeriesViewModel3D
                Public Property SeriesType As String ' this can contain any value, but for this example, lets say you have values like "Bar", "Point", etc.
                'other properties here
            End Class
            ' << radchartview3d-populating-data-seriesprovider-block_5-vb
        End Class





        ' >> radchartview3d-populating-data-seriesprovider-block_11-vb
        Private Sub ChartSeriesProvider3D_SeriesCreated(sender As Object, e As ChartSeries3DCreatedEventArgs)
            If TypeOf e.Series Is PointSeries3D Then
                Dim pointSeries = CType(e.Series, PointSeries3D)
                pointSeries.DefaultVisualMaterial = New DiffuseMaterial(Brushes.Purple)
            End If
        End Sub
        ' << radchartview3d-populating-data-seriesprovider-block_11-vb
        Friend Class WrapperClass3D
            ' >> radchartview3d-populating-data-seriesprovider-block_13-vb
            Public Class PlotInfo3D
                Public Property X As Object
                Public Property Y As Object
                Public Property Z As Double
            End Class

            Public Class SeriesViewModel3D
                Public Property SeriesType As String

                Public Property Items As ObservableCollection(Of PlotInfo3D)
            End Class

            Public Class MainViewModel
                Public Property Data As ObservableCollection(Of SeriesViewModel3D)

                Public Sub New()
                    Data = New ObservableCollection(Of SeriesViewModel3D)() From {
                           New SeriesViewModel3D() With {
        .SeriesType = "Bar",
                                   .Items = New ObservableCollection(Of PlotInfo3D)() From {
            New PlotInfo3D() With {
                 .X = "A",
                 .Y = 2020,
                 .Z = 5
             },
            New PlotInfo3D() With {
                 .X = "B",
                 .Y = 2020,
                 .Z = 7
             },
            New PlotInfo3D() With {
                 .X = "C",
                 .Y = 2020,
                 .Z = 6
             },
            New PlotInfo3D() With {
                 .X = "D",
                 .Y = 2020,
                 .Z = 8
             },
            New PlotInfo3D() With {
                 .X = "E",
                 .Y = 2020,
                 .Z = 4
             }
        }
    },
                           New SeriesViewModel3D() With {
        .SeriesType = "Bar",
                                   .Items = New ObservableCollection(Of PlotInfo3D)() From {
            New PlotInfo3D() With {
                 .X = "A",
                 .Y = 2021,
                 .Z = 15
             },
            New PlotInfo3D() With {
                 .X = "B",
                 .Y = 2021,
                 .Z = 18
             },
            New PlotInfo3D() With {
                 .X = "C",
                 .Y = 2021,
                 .Z = 19
             },
            New PlotInfo3D() With {
                 .X = "D",
                 .Y = 2021,
                 .Z = 23
             },
            New PlotInfo3D() With {
                 .X = "E",
                 .Y = 2021,
                 .Z = 17
             }
        }
    },
                           New SeriesViewModel3D() With {
        .SeriesType = "Point",
                                   .Items = New ObservableCollection(Of PlotInfo3D)() From {
            New PlotInfo3D() With {
                 .X = "A",
                 .Y = 2022,
                 .Z = 21
             },
            New PlotInfo3D() With {
                 .X = "B",
                 .Y = 2022,
                 .Z = 25
             },
            New PlotInfo3D() With {
                 .X = "C",
                 .Y = 2022,
                 .Z = 26
             },
            New PlotInfo3D() With {
                 .X = "D",
                 .Y = 2022,
                 .Z = 25
             },
            New PlotInfo3D() With {
                 .X = "E",
                 .Y = 2022,
                 .Z = 21
             }
        }
    }
}
                End Sub
            End Class
            ' << radchartview3d-populating-data-seriesprovider-block_13-vb
        End Class
    End Class
    ' >> radchartview3d-populating-data-seriesprovider-block_7-vb
    Public Class SeriesTypeConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            Dim seriesType = CStr(value)
            If Equals(seriesType, "Point") Then
                Return GetType(PointSeries3D)
            Else
                Return GetType(BarSeries3D)
            End If
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Throw New NotImplementedException()
        End Function
    End Class
    ' << radchartview3d-populating-data-seriesprovider-block_7-vb
End Namespace
