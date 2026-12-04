Imports System.Windows
Imports System.Collections.ObjectModel
Imports System.Windows.Media
Imports System.Windows.Media.Media3D
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class SeriesSurfaceseries3d
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview3d-series-surfaceseries3d-example_7_defining_the_view_model_of_the_data_points-vb
        Public Class PlotInfo
            Public Property XValue As String
            Public Property YValue As String
            Public Property ZValue As Double
            Public Property Color As Color
        End Class
        ' << radchartview3d-series-surfaceseries3d-example_7_defining_the_view_model_of_the_data_points-vb



        Private Sub SetSurfaceDataContext()
            ' >> radchartview3d-series-surfaceseries3d-example_8_setting_up_the_datacontext-vb
            Dim source = New ObservableCollection(Of PlotInfo)() From {
    New PlotInfo() With {
        .XValue = "1",
        .YValue = "1",
        .ZValue = 9,
        .Color = ColorConverter.ConvertFromString("#C02E1D")
    },
    New PlotInfo() With {
        .XValue = "2",
        .YValue = "1",
        .ZValue = 7,
        .Color = ColorConverter.ConvertFromString("#D94E1F")
    },
    New PlotInfo() With {
        .XValue = "3",
        .YValue = "1",
        .ZValue = 6,
        .Color = ColorConverter.ConvertFromString("#F16C20")
    },
    New PlotInfo() With {
        .XValue = "4",
        .YValue = "1",
        .ZValue = 5,
        .Color = ColorConverter.ConvertFromString("#EF8B2C")
    },
    New PlotInfo() With {
        .XValue = "5",
        .YValue = "1",
        .ZValue = 6.5,
        .Color = ColorConverter.ConvertFromString("#ECAA38")
    },
    New PlotInfo() With {
        .XValue = "6",
        .YValue = "1",
        .ZValue = 6,
        .Color = ColorConverter.ConvertFromString("#FDB813")
    },
    New PlotInfo() With {
        .XValue = "7",
        .YValue = "1",
        .ZValue = 5,
        .Color = ColorConverter.ConvertFromString("#EBC844")
    },
    New PlotInfo() With {
        .XValue = "8",
        .YValue = "1",
        .ZValue = 4,
        .Color = ColorConverter.ConvertFromString("#EEF66C")
    },
    New PlotInfo() With {
        .XValue = "1",
        .YValue = "2",
        .ZValue = 9,
        .Color = ColorConverter.ConvertFromString("#0D3C55")
    },
    New PlotInfo() With {
        .XValue = "2",
        .YValue = "2",
        .ZValue = 7,
        .Color = ColorConverter.ConvertFromString("#0F5B78")
    },
    New PlotInfo() With {
        .XValue = "3",
        .YValue = "2",
        .ZValue = 6,
        .Color = ColorConverter.ConvertFromString("#117899")
    },
    New PlotInfo() With {
        .XValue = "4",
        .YValue = "2",
        .ZValue = 5,
        .Color = ColorConverter.ConvertFromString("#1395BA")
    },
    New PlotInfo() With {
        .XValue = "5",
        .YValue = "2",
        .ZValue = 6.5,
        .Color = ColorConverter.ConvertFromString("#5CA793")
    },
    New PlotInfo() With {
        .XValue = "6",
        .YValue = "2",
        .ZValue = 6,
        .Color = ColorConverter.ConvertFromString("#54A421")
    },
    New PlotInfo() With {
        .XValue = "7",
        .YValue = "2",
        .ZValue = 5,
        .Color = ColorConverter.ConvertFromString("#A2B86C")
    },
    New PlotInfo() With {
        .XValue = "8",
        .YValue = "2",
        .ZValue = 4,
        .Color = ColorConverter.ConvertFromString("#98DA6B")
    }
}

            Me.surfaceSeries.DataContext = source
            ' << radchartview3d-series-surfaceseries3d-example_8_setting_up_the_datacontext-vb
        End Sub



        ' >> radchartview3d-series-surfaceseries3d-example_11_setting_display_direction-vb
        Private Sub SetTriangleIndices()
            Me.surfaceSeries.TriangleIndices = GetTriangleIndices()
        End Sub
        Private Function GetTriangleIndices() As Int32Collection
            'get the triangle indices
            Return New Int32Collection()
        End Function
        ' << radchartview3d-series-surfaceseries3d-example_11_setting_display_direction-vb




        Private Sub SetSurfacePointSize()
            ' >> radchartview3d-series-surfaceseries3d-example_13_setting_point_size_in_code-vb
            Me.surfaceSeries.PointSize = New Size3D(60, 60, 60)
            ' << radchartview3d-series-surfaceseries3d-example_13_setting_point_size_in_code-vb
        End Sub
    End Class




    Friend Class WrapperClass
        Inherits UserControl
        ' >> radchartview3d-series-surfaceseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-vb
        Public Class PlotInfo
            Public Property XValue As Double
            Public Property YValue As Double
            Public Property ZValue As Double
        End Class

        Private Sub SetDataContext()
            '.......
            DataContext = New ObservableCollection(Of PlotInfo) From {
    New PlotInfo With {
    .XValue = 10,
    .YValue = 20,
    .ZValue = 150
}
}
'....
        End Sub
        ' << radchartview3d-series-surfaceseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-vb
    End Class
End Namespace
