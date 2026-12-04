Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class HowtoCreateCustomConnectioncap
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


    End Class
    ' >> raddiagram-howto-create-custom-connectioncap-block_1-vb
    Public Class CustomConnection
        Inherits RadDiagramConnection
        Protected Overrides Function CreateSourceCapGeometry(startPoint As Point, endPoint As Point, ByRef baseLineStart As Point) As PathFigure
            baseLineStart = startPoint
            Dim result = CreateMyCap(startPoint)

            Return result
        End Function

        Protected Overrides Function CreateTargetCapGeometry(startPoint As Point, endPoint As Point, ByRef baseLineEnd As Point) As PathFigure
            baseLineEnd = startPoint
            Dim result = CreateMyCap(startPoint)

            Return result
        End Function

        Private Function CreateMyCap(startPoint As Point) As PathFigure
            Dim result = New PathFigure()
            result.StartPoint = startPoint

            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X, startPoint.Y - 2)
            })
            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X + 4, startPoint.Y - 5)
            })
            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X + 6, startPoint.Y - 3)
            })
            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X + 2, startPoint.Y)
            })

            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X + 6, startPoint.Y + 3)
            })
            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X + 4, startPoint.Y + 5)
            })
            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X, startPoint.Y + 2)
            })

            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X - 4, startPoint.Y + 5)
            })
            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X - 6, startPoint.Y + 3)
            })
            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X - 2, startPoint.Y)
            })

            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X - 6, startPoint.Y - 3)
            })
            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X - 4, startPoint.Y - 5)
            })
            result.Segments.Add(New LineSegment() With {
                .Point = New Point(startPoint.X, startPoint.Y - 2)
            })
            Return result
        End Function
    End Class
    ' << raddiagram-howto-create-custom-connectioncap-block_1-vb
End Namespace
