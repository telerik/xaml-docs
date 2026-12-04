Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams
Imports Telerik.Windows.Diagrams.Core
Imports System.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class PopulatingWithDataDataCodeBehind
        Inherits Window
        Private LayoutRoot As Grid
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddiagram-populating-with-data-data-code-behind-block_1-vb
        Private Sub GenerateRadDiagram()
            Dim diagram As RadDiagram = New RadDiagram()

            Dim shapeCloud As RadDiagramShape = New RadDiagramShape() With {
    .Width = 180,
    .Height = 100,
    .Position = New Point() With {
        .X = 100,
        .Y = 100
    },
    .Content = "Cloud"
}
            shapeCloud.Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.CloudShape)

            Dim dbShape As RadDiagramShape = New RadDiagramShape() With {
    .Width = 80,
    .Height = 100,
    .Position = New Point() With {
        .X = 400,
        .Y = 100
    },
    .Content = "DB"
}
            dbShape.Geometry = ShapeFactory.GetShapeGeometry(FlowChartShapeType.Database2Shape)

            Dim connection As RadDiagramConnection = New RadDiagramConnection() With {
    .Source = shapeCloud,
    .SourceConnectorPosition = ConnectorPosition.Right,
    .Target = dbShape,
    .TargetConnectorPosition = ConnectorPosition.Left,
    .SourceCapType = CapType.Arrow4,
    .TargetCapType = CapType.Arrow5Filled,
    .Content = New TextBlock() With {
        .Text = " Connection ",
        .Foreground = New SolidColorBrush() With {
            .Color = Colors.Blue
        }
    }
}
            diagram.Items.Add(shapeCloud)
            diagram.Items.Add(dbShape)
            diagram.Items.Add(connection)
            diagram.SelectAll()

            LayoutRoot.Children.Add(diagram)
        End Sub
        ' << raddiagram-populating-with-data-data-code-behind-block_1-vb

        ' >> raddiagram-populating-with-data-data-code-behind-block_2-vb
        Public Shared Function CreateCircle(radiusX As Double, radiusY As Double, center As Point) As RadDiagramShape
            Return New RadDiagramShape()
        End Function
        Public Shared Function CreateRectangle(rect As Rect) As RadDiagramShape
            Return New RadDiagramShape()
        End Function
        Public Shared Function GetShapeGeometry(shapeType As ArrowShapeType) As Geometry
            Return ShapeFactory.GetShapeGeometry(shapeType)
        End Function
        Public Shared Function GetShapeGeometry(shapeType As CommonShapeType) As Geometry
            Return ShapeFactory.GetShapeGeometry(shapeType)
        End Function
        Public Shared Function GetShapeGeometry(shapeType As FlowChartShapeType) As Geometry
            Return ShapeFactory.GetShapeGeometry(shapeType)
        End Function
        ' << raddiagram-populating-with-data-data-code-behind-block_2-vb
    End Class
End Namespace
