Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.Map
Imports System.Collections.Generic
Imports System
Imports System.Linq

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerShapesVirtualization
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        ' >> radmap-features-visualization-layer-shapes-virtualization-block_3-vb
        Public Partial Class MainPage
            Inherits UserControl
            Private mapShapeDataVirtualizationSource As MapShapeDataVirtualizationSource = New MapShapeDataVirtualizationSource()
            Private busyIndicator As RadBusyIndicator = New RadBusyIndicator()
            Public Sub New()
                AddHandler Loaded, AddressOf MainPage_Loaded
            End Sub

            Private Sub MainPage_Loaded(sender As Object, e As RoutedEventArgs)
                mapShapeDataVirtualizationSource.BusyIndicator = busyIndicator
                mapShapeDataVirtualizationSource.ReadAsync()
            End Sub
        End Class

        ' << radmap-features-visualization-layer-shapes-virtualization-block_3-vb
    End Class
    ' >> radmap-features-visualization-layer-shapes-virtualization-block_4-vb
    Public Class ShapeDataVirtualizer
        Implements IMapItemsVirtualizationSource
        Private sateData As List(Of ExtendedDataProvider)
        Private countyData As List(Of ExtendedDataProvider)
        Private firstRequest As Boolean = True
        Private layerField As WeakReference = Nothing

        Public Sub New()
            StartRead()
        End Sub

        ''' <summary>
        ''' Gets or sets the layer this virtualization source belongs to.
        ''' </summary>
        Private Property Layer As VisualizationLayer
            Get
                If layerField IsNot Nothing AndAlso layerField.IsAlive Then
                    Return TryCast(layerField.Target, VisualizationLayer)
                Else
                    Return Nothing
                End If
            End Get

            Set(value As VisualizationLayer)
                layerField = If(value IsNot Nothing, New WeakReference(value), Nothing)
            End Set
        End Property

        Public Sub MapItemsRequest(sender As Object, e As MapItemsRequestEventArgs) Implements IMapItemsVirtualizationSource.MapItemsRequest
            If firstRequest Then
                Layer = e.Layer
                firstRequest = False
            End If

            QueryItems(e)
        End Sub

        Private Sub QueryItems(e As MapItemsRequestEventArgs)
            Dim shapes As List(Of ExtendedDataProvider) = Nothing
            If sateData IsNot Nothing AndAlso countyData IsNot Nothing Then
                Dim query As IEnumerable(Of ExtendedDataProvider)

                If e.MinZoom < 8 Then
                    ' Sate zoom level 
                    query = From item In sateData Where ShouldBeAdded(e.Region, item) Select item
                Else
                    ' County zoom level
                    query = From item In countyData Where ShouldBeAdded(e.Region, item) Select item
                End If

                shapes = query.ToList()
            End If

            e.CompleteItemsRequest(shapes)
        End Sub

        Private Function ShouldBeAdded(rect As LocationRect, item As ExtendedDataProvider) As Boolean
            Dim shape As MapShapeData = TryCast(item, MapShapeData)
            If shape IsNot Nothing Then
                Return rect.Intersect(shape.GeoBounds)
            End If

            Return rect.Contains(item.Location)
        End Function

        Private Sub StartRead()
            Dim stateReader As AsyncShapeFileReader = New AsyncShapeFileReader() With {
    .Source = New Uri("/ShapeVirtualization;component/Resources/usa_states.shp", UriKind.Relative),
    .ToolTipFormat = "STATE_NAME"
}

            AddHandler stateReader.PreviewReadShapeDataCompleted, AddressOf State_PreviewReadShapeDataCompleted
            stateReader.ReadAsync()

            Dim cuntyReader As AsyncShapeFileReader = New AsyncShapeFileReader() With {
    .Source = New Uri("/ShapeVirtualization;component/Resources/County.shp", UriKind.Relative),
    .ToolTipFormat = "{COUNTY} ({STATE})"
}

            AddHandler cuntyReader.PreviewReadShapeDataCompleted, AddressOf County_PreviewReadShapeDataCompleted
            cuntyReader.ReadAsync()
        End Sub

        Private Sub State_PreviewReadShapeDataCompleted(sender As Object, e As PreviewReadShapeDataCompletedEventArgs)
            sateData = e.Items
            RefreshVisualizationLayer()
        End Sub

        Private Sub County_PreviewReadShapeDataCompleted(sender As Object, e As PreviewReadShapeDataCompletedEventArgs)
            countyData = e.Items
            RefreshVisualizationLayer()
        End Sub

        Private Sub RefreshVisualizationLayer()
            If Layer IsNot Nothing Then
                Layer.RefreshVirtualSource()
            End If
        End Sub
    End Class

    ' << radmap-features-visualization-layer-shapes-virtualization-block_4-vb


End Namespace
