Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Diagrams

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class DiagramItemsShapeRaddiagramsFeaturesShapesPredefinedShapes
        Inherits Window
        Private diagramShape As RadDiagramShape
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-diagram-items-shape-raddiagrams-features-shapes-predefined-shapes-create_a_geometry_in_code_behind-vb
            Dim arrowGeometry = ShapeFactory.GetShapeGeometry(ArrowShapeType.Arrow1)
            diagramShape.Geometry = arrowGeometry
            ' << raddiagram-diagram-items-shape-raddiagrams-features-shapes-predefined-shapes-create_a_geometry_in_code_behind-vb
        End Sub


    End Class
End Namespace
