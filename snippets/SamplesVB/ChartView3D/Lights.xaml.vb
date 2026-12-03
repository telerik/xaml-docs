Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media.Media3D

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class Lights
        Inherits Window
        Private chart3D As RadCartesianChart3D
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchartview3d-lights-example_2_adding_lights_in_the_chart_in_code-vb
            chart3D.Lights.Add(New DirectionalLight())
            ' << radchartview3d-lights-example_2_adding_lights_in_the_chart_in_code-vb
        End Sub


    End Class
End Namespace
