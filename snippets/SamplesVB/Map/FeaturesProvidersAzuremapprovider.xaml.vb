Imports System.Windows
Imports Telerik.Windows.Controls.Map.VectorTiles.Rendering
Imports System.Linq
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersAzuremapprovider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-providers-azuremapprovider-block_4-vb
        Private Sub AzureMapsProvider_NoStyleVectorTileRendering(sender As Object, e As NoStyleVectorTileRenderingEventArgs)
            Dim trafficLayer As VectorTileLayerRenderInfo = e.Layers.Where(Function(x) Equals(x.Name, "Traffic flow")).FirstOrDefault()

            If trafficLayer IsNot Nothing Then
                For Each featureInfo In trafficLayer.Features
                    ' Set layer type 
                    featureInfo.LayerType = Telerik.Windows.Controls.Map.VectorTiles.Styles.LayerType.Line

                    ' Get data values from Properties.
                    Dim trafficValue As Double = featureInfo.Properties("traffic_level")

                    If trafficValue < 0 Then
                        featureInfo.Cancel = True
                    End If

                    If Not featureInfo.Cancel Then
                        featureInfo.Paint.LineWidth = 2

                        SetLineColor(featureInfo, trafficValue)
                    End If
                Next
            End If
        End Sub

        Private Sub SetLineColor(featureInfo As VectorTileFeatureRenderInfo, trafficValue As Double)
            If trafficValue >= 0 AndAlso trafficValue < 50 Then
                featureInfo.Paint.LineColor = Brushes.Green.Color
            ElseIf trafficValue >= 50 AndAlso trafficValue < 65 Then
                featureInfo.Paint.LineColor = Brushes.Yellow.Color
            ElseIf trafficValue >= 65 Then
                featureInfo.Paint.LineColor = Brushes.Red.Color
            End If
        End Sub
        ' << radmap-features-providers-azuremapprovider-block_4-vb

    End Class
End Namespace
