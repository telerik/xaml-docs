Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media.Media3D

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class Camera
        Inherits Window
        Private chart As RadCartesianChart3D
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview3d-camera-example_1_getting_setting_the_chart_camera-vb
            ' Getting the camera
            Dim camera = chart.Camera

            ' Setting the camera
            chart.Camera = New OrthographicCamera()
            ' << radchartview3d-camera-example_1_getting_setting_the_chart_camera-vb
        End Sub
    End Class
End Namespace
