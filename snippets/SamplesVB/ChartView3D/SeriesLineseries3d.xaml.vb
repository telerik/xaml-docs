Imports Telerik.Windows.Controls.ChartView
Imports System.Windows
Imports System
Imports System.Collections.ObjectModel
Imports System.Windows.Media
Imports System.Windows.Media.Media3D

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class SeriesLineseries3d
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchartview3d-series-lineseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-vb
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
        ' << radchartview3d-series-lineseries3d-example_2_defining_a_model_for_the_data_points_and_setting_up_the_data_context-vb

        Private Sub SetPointSize()
            Dim lineSeries As LineSeries3D = New LineSeries3D()
            ' >> radchartview3d-series-lineseries3d-example_5_setting_point_size_in_code-vb
            lineSeries.PointSize = New Size3D(60, 60, 60)
            ' << radchartview3d-series-lineseries3d-example_5_setting_point_size_in_code-vb
        End Sub






    End Class

    ' >> radchartview3d-series-lineseries3d-example_9_implementing_a_material_selector-vb
    Public Class LineMaterialSelector
        Inherits MaterialSelector
        Private Shared randomNumberGenerator As Random = New Random()
        Public Overrides Function SelectMaterial(context As Object) As Material
            Dim brush As Brush = GetRandomBrush()
            Return New DiffuseMaterial(brush)
        End Function

        Private Shared Function GetRandomBrush() As Brush
            Dim red As Byte = randomNumberGenerator.Next(1, 255)
            Dim green As Byte = randomNumberGenerator.Next(1, 255)
            Dim blue As Byte = randomNumberGenerator.Next(1, 255)
            Return New SolidColorBrush(Color.FromRgb(red, green, blue))
        End Function
    End Class
    ' << radchartview3d-series-lineseries3d-example_9_implementing_a_material_selector-vb

    ' >> radchartview3d-series-lineseries3d-example_11_implementing_a_geometry_selector-vb
    Public Class LineGeometrySelector
        Inherits Geometry3DSelector
        Public Property Geometry1 As Geometry3D
        Public Property Geometry2 As Geometry3D

        Private count As Integer = 0
        Public Overrides Function SelectGeometry(context As Object) As Geometry3D
            count += 1
            If count Mod 2 = 0 Then
                Return Geometry1
            End If
            Return Geometry2
        End Function
    End Class
    ' << radchartview3d-series-lineseries3d-example_11_implementing_a_geometry_selector-vb
End Namespace
