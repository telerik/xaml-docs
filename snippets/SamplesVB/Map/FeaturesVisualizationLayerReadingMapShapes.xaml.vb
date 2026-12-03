Imports System
Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerReadingMapShapes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-visualization-layer-reading-map-shapes-block_7-vb
            Me.visualizationLayer.Reader.ToolTipFormat = "CNTRY_NAME"
            ' << radmap-features-visualization-layer-reading-map-shapes-block_7-vb

            ' >> radmap-features-visualization-layer-reading-map-shapes-block_9-vb
            Me.visualizationLayer.Reader.ToolTipFormat = "{SQKM|F2}"
            ' << radmap-features-visualization-layer-reading-map-shapes-block_9-vb

            ' >> radmap-features-visualization-layer-reading-map-shapes-block_11-vb
            Me.visualizationLayer.Reader.ToolTipFormat = "{CNTRY_NAME} - {SQKM|#,#.0} sq. km."
            ' << radmap-features-visualization-layer-reading-map-shapes-block_11-vb
        End Sub




        ' >> radmap-features-visualization-layer-reading-map-shapes-block_3-vb
        Private Sub ExampleLoaded(sender As Object, e As RoutedEventArgs)
            Me.busyIndicator.IsIndeterminate = False
            Me.busyIndicator.IsBusy = True
            Me.mapShapeDataReader.Source = New Uri("/TestMapFeatures;component/Resources/GeoData/zt06_d00.shp", UriKind.Relative)
        End Sub

        Private Sub OnProgressChanged(sender As Object, e As ComponentModel.ProgressChangedEventArgs)
            Me.busyIndicator.ProgressValue = e.ProgressPercentage
            If e.ProgressPercentage >= 100 Then
                Me.busyIndicator.IsIndeterminate = True
                Me.busyIndicator.BusyContent = "Refresh layer"
            End If
        End Sub
        Private Sub OnReadShapeDataCompleted(sender As Object, e As ReadShapeDataCompletedEventArgs)
            If Me.busyIndicator IsNot Nothing Then
                Me.busyIndicator.IsBusy = False
            End If
        End Sub
        ' << radmap-features-visualization-layer-reading-map-shapes-block_3-vb

        Private reader As AsyncShapeFileReader = New AsyncShapeFileReader()

        ' >> radmap-features-visualization-layer-reading-map-shapes-block_5-vb
        Private Sub AsyncShapeFileReader_PreviewReadShapeData(sender As Object, e As PreviewReadShapeDataCompletedEventArgs)
            If e.Items.Count > 0 Then
                Dim shape = e.Items(0)

                ' if(....) your condition for cancelling here

                reader.CancelAsync()
            End If
        End Sub
        ' << radmap-features-visualization-layer-reading-map-shapes-block_5-vb


        Private Sub Test12()
            ' >> radmap-features-visualization-layer-reading-map-shapes-block_15-vb
            Me.mapShapeDataReader.SourceCollection.Add(New AsyncReaderSource() With {
.Source = New Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_base.shp", UriKind.RelativeOrAbsolute)
})
            Me.mapShapeDataReader.SourceCollection.Add(New AsyncReaderSource() With {
.Source = New Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_Corridors.shp", UriKind.RelativeOrAbsolute)
})
            Me.mapShapeDataReader.SourceCollection.Add(New AsyncReaderSource() With {
.Source = New Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_ServiceRooms.shp", UriKind.RelativeOrAbsolute)
})
            Me.mapShapeDataReader.SourceCollection.Add(New AsyncReaderSource() With {
.Source = New Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_LiftsAndLadders.shp", UriKind.RelativeOrAbsolute)
})
            Me.mapShapeDataReader.SourceCollection.Add(New AsyncReaderSource() With {
.Source = New Uri("/TestMapFeatures;component/Resources/GeoData/Hotel/Hotel_Rooms.shp", UriKind.RelativeOrAbsolute)
})

            Me.mapShapeDataReader.ReadAsync()
            ' << radmap-features-visualization-layer-reading-map-shapes-block_15-vb
        End Sub
    End Class
End Namespace
