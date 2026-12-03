Imports System.Windows
Imports System.Windows.Media.Media3D
Imports Telerik.Windows.Controls.ChartView
Imports WpfApplication.SamplesCS.ChartView

Namespace WpfApplication.SamplesCS.ChartView3D
    Public Partial Class StylesAndTemplatesCutomizing3dSeries
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub




        Friend Class ModelA

        End Class
        Friend Class ModelB

        End Class
    End Class

    ' >> radchartview3d-styles-and-templates-cutomizing-3d-series-example_4_implementing_material_selector-vb
    Public Class MyDefaultVisualMaterialSelector
        Inherits MaterialSelector
        Public Property MaterialA As Material
        Public Property MaterialB As Material

        Public Overrides Function SelectMaterial(context As Object) As Material
            If TypeOf context Is ModelA Then
                Return MaterialA
            ElseIf TypeOf context Is ModelB Then
                Return MaterialB
            Else
                Return MyBase.SelectMaterial(context)
            End If
        End Function
    End Class
    ' << radchartview3d-styles-and-templates-cutomizing-3d-series-example_4_implementing_material_selector-vb

    ' >> radchartview3d-styles-and-templates-cutomizing-3d-series-example_6_implementing_geometry_selector-vb
    Public Class MyDefaultGeometry3DSelector
        Inherits Geometry3DSelector
        Public Property GeometryA As Geometry3D
        Public Property GeometryB As Geometry3D

        Public Overrides Function SelectGeometry(context As Object) As Geometry3D
            If TypeOf context Is ModelA Then
                Return GeometryA
            ElseIf TypeOf context Is ModelB Then
                Return GeometryB
            Else
                Return MyBase.SelectGeometry(context)
            End If
        End Function
    End Class
    ' << radchartview3d-styles-and-templates-cutomizing-3d-series-example_6_implementing_geometry_selector-vb

    Public Class DefaultVisualGeometrySelector
        Inherits Geometry3DSelector
        Public Property GeometryA As Geometry3D
        Public Property GeometryB As Geometry3D

        Public Overrides Function SelectGeometry(context As Object) As Geometry3D
            If TypeOf context Is ModelA Then
                Return GeometryA
            ElseIf TypeOf context Is ModelB Then
                Return GeometryB
            Else
                Return MyBase.SelectGeometry(context)
            End If
        End Function
    End Class
End Namespace
