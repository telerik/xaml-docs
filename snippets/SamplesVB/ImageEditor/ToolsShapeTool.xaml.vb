Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Media.Imaging.Shapes
Imports Telerik.Windows.Media.Imaging.Tools

Namespace WpfApplication.SamplesCS.ImageEditor
    Public Partial Class ToolsShapeTool
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radimageeditor-tools-shape-tool-example_5_add_custom_shape_to_the_shape_tool-vb
            Dim tool As ShapeTool = New ShapeTool()
            tool.Shapes.Add(New RectangleShape())
            tool.Shapes.Add(New EllipseShape())
            tool.Shapes.Add(New LineShape())
            tool.Shapes.Add(New TelerikLogo())
            ' << radimageeditor-tools-shape-tool-example_5_add_custom_shape_to_the_shape_tool-vb
        End Sub
    End Class

    ' >> radimageeditor-tools-shape-tool-example_3_inherit_the_ishape_interface-vb
    ' << radimageeditor-tools-shape-tool-example_3_inherit_the_ishape_interface-vb
    Public Class TelerikLogo
        Implements IShape
        Public ReadOnly Property DisplayName As String Implements IShape.DisplayName
            Get
                Return CSharpImpl.__Throw(Of Object)(New NotImplementedException())
            End Get
        End Property

        Public Function GetShapeGeometry() As Geometry Implements IShape.GetShapeGeometry
            Throw New NotImplementedException()
        End Function

        Private Class CSharpImpl
            <Obsolete("Please refactor calling code to use normal throw statements")>
            Shared Function __Throw(Of T)(ByVal e As Exception) As T
                Throw e
            End Function
        End Class
    End Class

    Public Class TelerikLogoImpl
        ' >> radimageeditor-tools-shape-tool-example_4_implement_custom_shape-vb
        Public ReadOnly Property DisplayName As String
            Get
                Return "Telerik"
            End Get
        End Property

        Public Function GetShapeGeometry() As Geometry
            Dim outer As PathFigure = New PathFigure()
            outer.IsClosed = True
            outer.StartPoint = New Point(0, 2.5)
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(2.5, 0)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(5, 2.5)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(7.5, 0)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(10, 2.5)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(9, 3.5)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(7.5, 2)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(6, 3.5)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(8.5, 6)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(5, 9.5)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(1.5, 6)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(4, 3.5)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(2.5, 2)
            })
            outer.Segments.Add(New LineSegment() With {
                .Point = New Point(1, 3.5)
            })

            Dim inner As PathFigure = New PathFigure()
            inner.StartPoint = New Point(3.5, 6)
            inner.IsClosed = True
            inner.Segments.Add(New LineSegment() With {
                .Point = New Point(5, 7.5)
            })
            inner.Segments.Add(New LineSegment() With {
                .Point = New Point(6.5, 6)
            })
            inner.Segments.Add(New LineSegment() With {
                .Point = New Point(5, 4.5)
            })

            Dim logoGeometry As PathGeometry = New PathGeometry()
            logoGeometry.Figures.Add(inner)
            logoGeometry.Figures.Add(outer)

            Return logoGeometry
        End Function
        ' << radimageeditor-tools-shape-tool-example_4_implement_custom_shape-vb
    End Class
End Namespace
