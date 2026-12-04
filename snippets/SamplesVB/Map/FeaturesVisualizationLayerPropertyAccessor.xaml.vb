Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.ComponentModel
Imports Telerik.Windows.Controls.Map
Imports System
Imports System.Collections

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerPropertyAccessor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-visualization-layer-property-accessor-block_1-vb
        Public Class MapItem
            Implements INotifyPropertyChanged, INotifyLocationChanged
            Private baseZoomLevelField As Double = Double.NaN
            Private captionField As String = String.Empty
            Private locationField As Location = Location.Empty
            Private zoomRangeField As ZoomRange = ZoomRange.Empty

            Public Sub New(caption As String, pointLocation As Location, baseZoomLevel As Double, currentZoomRange As ZoomRange)
                Me.Caption = caption
                Me.Location = pointLocation
                Me.BaseZoomLevel = baseZoomLevel
                Me.ZoomRange = currentZoomRange
            End Sub

            Public Event LocationChanged As EventHandler(Of LocationChangedEventArgs) Implements INotifyLocationChanged.LocationChanged

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Public Property BaseZoomLevel As Double
                Get
                    Return baseZoomLevelField
                End Get
                Set(value As Double)
                    baseZoomLevelField = value
                    OnPropertyChanged("BaseZoomLevel")
                End Set
            End Property

            Public Property Caption As String
                Get
                    Return captionField
                End Get

                Set(value As String)
                    captionField = value
                    OnPropertyChanged("Caption")
                End Set
            End Property

            Public Property Location As Location
                Get
                    Return locationField
                End Get

                Set(value As Location)
                    Dim oldLocation = locationField
                    locationField = value
                    OnPropertyChanged("Location")
                    OnLocationChanged(oldLocation, locationField)
                End Set
            End Property

            Public Property ZoomRange As ZoomRange
                Get
                    Return zoomRangeField
                End Get

                Set(value As ZoomRange)
                    zoomRangeField = value
                    OnPropertyChanged("ZoomRange")
                End Set
            End Property

            Private Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub

            Public Sub OnLocationChanged(oldLocation As Location, newLocation As Location)
                RaiseEvent LocationChanged(Me, New LocationChangedEventArgs(oldLocation, newLocation))
            End Sub
        End Class
        ' << radmap-features-visualization-layer-property-accessor-block_1-vb

        ' >> radmap-features-visualization-layer-property-accessor-block_2-vb
        Public Class CustomPropertyAccessor
            Implements IMapPropertyAccessor
            Public Function GetDouble(item As Object, dataMember As DataMember) As Double Implements IMapPropertyAccessor.GetDouble
                Dim value = Double.NaN

                Dim mapItem As MapItem = TryCast(item, MapItem)
                If mapItem IsNot Nothing Then
                    Select Case dataMember
                        Case DataMember.MaxScale

                        Case DataMember.MinScale

                        Case DataMember.ZoomLevel
                            ' Base zoom level
                            value = mapItem.BaseZoomLevel
                    End Select
                End If

                Return value
            End Function

            Public Function GetHotspot(item As Object) As HotSpot Implements IMapPropertyAccessor.GetHotspot
                Return Nothing
            End Function

            Public Function GetLocation(item As Object) As Location Implements IMapPropertyAccessor.GetLocation
                Dim pointLocation = Location.Empty

                Dim mapItem As MapItem = TryCast(item, MapItem)
                If mapItem IsNot Nothing Then
                    pointLocation = mapItem.Location
                End If

                Return pointLocation
            End Function

            Public Function GetZIndex(item As Object) As Integer Implements IMapPropertyAccessor.GetZIndex
                Dim value = Integer.MinValue
                Return value
            End Function

            Public Function GetZoomRange(item As Object) As ZoomRange Implements IMapPropertyAccessor.GetZoomRange
                Dim currentZoomRange = ZoomRange.Empty

                Dim mapItem As MapItem = TryCast(item, MapItem)
                If mapItem IsNot Nothing Then
                    currentZoomRange = mapItem.ZoomRange
                End If

                Return currentZoomRange
            End Function
        End Class
        ' << radmap-features-visualization-layer-property-accessor-block_2-vb
        Private visualizationLayer As VisualizationLayer = New VisualizationLayer()
        ' >> radmap-features-visualization-layer-property-accessor-block_3-vb
        Public Sub VisualizationLayerSettings()
            visualizationLayer.PropertyAccessor = New CustomPropertyAccessor()
            visualizationLayer.UseDefaultPropertyAccessor = False
            visualizationLayer.ItemsSource = GetMapData()
        End Sub
        ' << radmap-features-visualization-layer-property-accessor-block_3-vb


        Private Function GetMapData() As IEnumerable
            Throw New NotImplementedException()
        End Function


    End Class
End Namespace
