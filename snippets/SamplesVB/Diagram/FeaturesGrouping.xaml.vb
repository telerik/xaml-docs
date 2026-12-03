Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Diagrams
Imports Telerik.Windows.Diagrams.Core
Imports System

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesGrouping
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> raddiagram-features-grouping-block_3-vb
            Me.diagram.Group("123", Me.diagram.Shapes(1), Me.diagram.Shapes(2), Me.diagram.Shapes(3))
            Me.diagram.Group("345", Me.diagram.Shapes(3), Me.diagram.Shapes(4), Me.diagram.Shapes(5))
            ' << raddiagram-features-grouping-block_3-vb

            ' >> raddiagram-features-grouping-block_4-vb
            Me.diagram.Group("123", Me.diagram.Shapes(1), Me.diagram.Shapes(2), Me.diagram.Shapes(3))
            Me.diagram.Group("123", Me.diagram.Shapes(3), Me.diagram.Shapes(4), Me.diagram.Shapes(5))
            ' << raddiagram-features-grouping-block_4-vb

            ' >> raddiagram-features-grouping-how_to_create_subgroups-vb
            Dim groupA = Me.diagram.Group("1-2", Me.diagram.Shapes(1), Me.diagram.Shapes(2))
            Dim groupB = Me.diagram.Group("3-4", Me.diagram.Shapes(3), Me.diagram.Shapes(4))
            Dim parentGroup = Me.diagram.Group("1-2-3-4", groupA, groupB)
            ' << raddiagram-features-grouping-how_to_create_subgroups-vb

            ' >> raddiagram-features-grouping-how_to_create_subgroups-vb
            Me.diagram.Group("1-2-3-4", Me.diagram.Shapes(1), Me.diagram.Shapes(2), Me.diagram.Shapes(3), Me.diagram.Shapes(4))
            Me.diagram.Group("1-2", Me.diagram.Shapes(1), Me.diagram.Shapes(2))
            ' << raddiagram-features-grouping-how_to_create_subgroups-vb

            ' >> raddiagram-features-grouping-ungrouping-vb
            Me.diagram.Ungroup(groupA, groupB)
            Me.diagram.Ungroup(Me.diagram.Groups.ToArray())
            ' << raddiagram-features-grouping-ungrouping-vb
        End Sub
        Private random As Random
        ' >> raddiagram-features-grouping-block_1-vb
        Private Sub RadButton_Click_1(sender As Object, e As RoutedEventArgs)
            For i = 1 To 20
                Dim shape As RadDiagramShape = New RadDiagramShape() With {
                    .Width = 30,
                    .Height = 30,
                    .Content = i
                }
                shape.Geometry = ShapeFactory.GetShapeGeometry(CommonShapeType.EllipseShape)
                shape.Position = New Point(random.Next(0, 900), random.Next(0, 200))
                Me.diagram.Items.Add(shape)
            Next
        End Sub
        ' << raddiagram-features-grouping-block_1-vb

        ' >> raddiagram-features-grouping-block_2-vb
        Private Sub RadButton_Click_3(sender As Object, e As RoutedEventArgs)
            Dim evenShapes As IShape() = Me.diagram.Shapes.Where(Function(x) Integer.Parse(x.Content.ToString()) Mod 2 = 0).ToArray()
            Dim oddShapes As IShape() = Me.diagram.Shapes.Where(Function(x) Integer.Parse(x.Content.ToString()) Mod 2 = 1).ToArray()
            Me.diagram.Group("Even", evenShapes)
            Me.diagram.Group("Odd", oddShapes)
        End Sub
        ' << raddiagram-features-grouping-block_2-vb


    End Class
End Namespace
