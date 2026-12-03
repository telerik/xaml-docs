Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerHeaturesClustering
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-visualization-layer-heatures-clustering-block_2-vb
        Private Sub VisualizationLayer_ClustersInvalidated(sender As Object, e As EventArgs)
            ' custom logic		
        End Sub
        ' << radmap-features-visualization-layer-heatures-clustering-block_2-vb

        ' >> radmap-features-visualization-layer-heatures-clustering-block_7-vb
        Private Sub ExpandClusterToPolygon(sender As Object, e As MouseButtonEventArgs)
            Dim element As FrameworkElement = TryCast(sender, FrameworkElement)
            If element IsNot Nothing Then
                Dim data As ClusterData = TryCast(element.DataContext, ClusterData)
                If data IsNot Nothing Then
                    If data.ClusterState <> ClusterState.ExpandedToPolygon Then
                        data.HideExpanded = False
                        data.ClusterState = ClusterState.ExpandedToPolygon
                    Else
                        data.ClusterState = ClusterState.Collapsed
                    End If
                End If
            End If

            e.Handled = True
        End Sub
        ' << radmap-features-visualization-layer-heatures-clustering-block_7-vb

        ' >> radmap-features-visualization-layer-heatures-clustering-block_8-vb
        Private Sub ExpandCluster(sender As Object, e As MouseButtonEventArgs)
            Dim element As FrameworkElement = TryCast(sender, FrameworkElement)
            If element IsNot Nothing Then
                Dim data As ClusterData = TryCast(element.DataContext, ClusterData)
                If data IsNot Nothing Then
                    If data.ClusterState <> ClusterState.Expanded Then
                        data.HideExpanded = False
                        data.ClusterState = ClusterState.Expanded
                    Else
                        data.ClusterState = ClusterState.Collapsed
                    End If
                End If
            End If

            e.Handled = True
        End Sub
        ' << radmap-features-visualization-layer-heatures-clustering-block_8-vb

    End Class
End Namespace
