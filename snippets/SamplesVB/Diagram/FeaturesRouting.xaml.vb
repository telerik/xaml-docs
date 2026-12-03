Imports System.Windows
Imports Telerik.Windows.Diagrams.Core
Imports Telerik.Windows.Controls.Diagrams
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.DiagramCodeSnippets
    Public Partial Class FeaturesRouting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-vb
            Me.diagram.RoutingService.Router = New CustomRouter()
            ' << raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-vb
        End Sub

        ' >> raddiagram-features-routing-example_3_setting_orgtreerouter-vb
        Public Sub MainPage()
            Me.InitializeComponent()
            Dim router As OrgTreeRouter = New OrgTreeRouter() With {
    .TreeLayoutType = TreeLayoutType.TreeDown,
    .ConnectionOuterSpacing = 20
}
            Me.diagram.RoutingService.Router = router
        End Sub
        ' << raddiagram-features-routing-example_3_setting_orgtreerouter-vb

        ' >> raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            PrepareShapesForTipOverTreeRouting()
            Dim settings As TreeLayoutSettings = New TreeLayoutSettings() With {
    .TreeLayoutType = TreeLayoutType.TipOverTree,
    .UnderneathVerticalSeparation = 50,
    .VerticalDistance = 50,
    .UnderneathHorizontalOffset = 50,
    .UnderneathVerticalTopOffset = 50
}
            settings.Roots.Add(Me.diagram.Shapes(0))
            Dim router As OrgTreeRouter = New OrgTreeRouter() With {
    .TreeLayoutType = TreeLayoutType.TipOverTree,
    .ConnectionOuterSpacing = 10
}
            Me.diagram.RoutingService.Router = router
            Me.diagram.Layout(LayoutType.Tree, settings)
        End Sub

        Private Sub PrepareShapesForTipOverTreeRouting()
            For Each item In Me.diagram.Shapes
                Dim connector = New RadDiagramConnector() With {
                    .Offset = New Point(0.2, 1)
                }
                connector.Name = CustomConnectorPosition.TreeLeftBottom
                item.Connectors.Add(connector)
            Next
        End Sub
        ' << raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-vb

        ' >> raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-vb
        Public Class CustomRouter
            Implements IRouter
            Public Function GetRoutePoints(connection As IConnection, showLastLine As Boolean) As IList(Of Point) Implements IRouter.GetRoutePoints
                Dim pointList As List(Of Point) = New List(Of Point)()
                Dim start = connection.StartPoint
                Dim [end] = connection.EndPoint

                pointList.Add(New Point(start.X + ([end].X - start.X) * 0.45, start.Y))
                pointList.Add(New Point((start.X + [end].X) / 2, (start.Y + [end].Y) / 2 - 50))
                pointList.Add(New Point((start.X + [end].X) / 2, (start.Y + [end].Y) / 2 + 50))
                pointList.Add(New Point(start.X + ([end].X - start.X) * 0.55, [end].Y))

                Return pointList
            End Function
        End Class
        ' << raddiagram-features-routing-example_4_specifing_raddiagram_in_xaml-vb


    End Class
End Namespace
