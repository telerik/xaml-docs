Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Map
Imports WpfApplication.SamplesCS.Map.HowToHowtoWraparoundVirtualizationVisualizationlayer

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToHowtoWraparoundVirtualizationVisualizationlayer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_1-vb
        Public Class CityLocation
            Inherits ViewModelBase
            Private lattitude As Double
            Private longitudeField As Double
            Private cityNameField As String
            Public Sub New(latitude As Double, longitude As Double, cityName As String)
                Me.Latitude = latitude
                Me.Longitude = longitude
                Me.CityName = cityName
            End Sub

            Public Property Latitude As Double
                Get
                    Return lattitude
                End Get
                Set(value As Double)
                    Dim old = Location
                    lattitude = value
                    OnPropertyChanged("Latitude")
                    OnPropertyChanged("Location")
                End Set
            End Property

            Public Property Longitude As Double
                Get
                    Return longitudeField
                End Get
                Set(value As Double)
                    Dim old = Location

                    longitudeField = value
                    OnPropertyChanged("Longitude")
                    OnPropertyChanged("Location")
                End Set
            End Property

            Public ReadOnly Property Location As Location
                Get
                    Return New Location(Latitude, Longitude)
                End Get
            End Property

            Public Property CityName As String
                Get
                    Return cityNameField
                End Get
                Set(value As String)
                    cityNameField = value
                    OnPropertyChanged("CityName")
                End Set
            End Property
        End Class
        ' << radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_1-vb

        ' >> radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_2-vb
        Public Class VirtualizationSource
            Implements IMapItemsVirtualizationSource
            Private isFirstRequest As Boolean = True
            Private map As RadMap
            Private dataContext As ExampleViewModel

            Public Sub New(dataContext As ExampleViewModel)
                Me.dataContext = dataContext
            End Sub

            Public Sub MapItemsRequest(sender As Object, eventArgs As MapItemsRequestEventArgs) Implements IMapItemsVirtualizationSource.MapItemsRequest
                If isFirstRequest Then
                    map = eventArgs.Layer.MapControl
                    isFirstRequest = False
                End If

                Dim minZoom = eventArgs.MinZoom
                ' Coercing (normalizing) the map portion of the request in normal [-180; 180] longitude range.
                Dim upperLeft = map.GetCoercedLocation(eventArgs.UpperLeft)
                Dim lowerRight = map.GetCoercedLocation(eventArgs.LowerRight)

                If dataContext Is Nothing Then Return
                Dim list = dataContext.GetCities(upperLeft.Latitude, upperLeft.Longitude, lowerRight.Latitude, lowerRight.Longitude)
                dataContext.SetCities(list, eventArgs)
            End Sub
        End Class
        ' << radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_2-vb



        ' >> radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_5-vb
        Public Sub SetSource()
            Me.visualizationLayer.VirtualizationSource = New VirtualizationSource(TryCast(Me.LayoutRoot.DataContext, ExampleViewModel))
        End Sub
        ' << radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_5-vb

    End Class
    ' >> radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_3-vb
    Public Class ExampleViewModel
        Inherits ViewModelBase
        Private mapProvider As MapProviderBase
        Public Property PinLocations As List(Of CityLocation)
        Public Sub New()
            SetProvider()
            ZoomLevel = 3
            Center = New Location(52.5243700, 13.4105300)
            PinLocations = New List(Of CityLocation)()
            GetLocations()
        End Sub

        Private Sub GetLocations()
            PinLocations.Add(New CityLocation(52.52437, 13.41053, "Berlin"))
            PinLocations.Add(New CityLocation(51.50853, -0.12574, "London"))
            PinLocations.Add(New CityLocation(52.37403, 4.88969, "Amsterdam"))
            PinLocations.Add(New CityLocation(40.41650, -3.70256, "Madrid"))
            PinLocations.Add(New CityLocation(41.38879, 2.15899, "Barcelona"))
            PinLocations.Add(New CityLocation(41.89193, 12.51133, "Rome"))
        End Sub

        Private Sub SetProvider()
            Dim provider As OpenStreetMapProvider = New OpenStreetMapProvider()
            provider.Layer = OpenStreetMapLayer.Humanitarian
            mapProvider = provider
        End Sub

        Public ReadOnly Property Provider As MapProviderBase
            Get
                Return mapProvider
            End Get
        End Property

        Private zoomLevelField As Integer
        Public Property ZoomLevel As Integer
            Get
                Return zoomLevelField
            End Get
            Set(value As Integer)
                If zoomLevelField <> value Then
                    zoomLevelField = value
                    OnPropertyChanged("ZoomLevel")
                End If
            End Set
        End Property

        Private centerField As Location
        Public Property Center As Location
            Get
                Return centerField
            End Get
            Set(value As Location)
                If centerField <> value Then
                    centerField = value
                    OnPropertyChanged("Center")
                End If
            End Set
        End Property
        Public Function GetCities(upperLeftLat As Double, upperLeftLong As Double, lowerRightLat As Double, lowerRightLong As Double) As List(Of CityLocation)
            Dim locations As List(Of CityLocation) = New List(Of CityLocation)()

            Dim latLonCondition = PinLocations.Where(Function(x) x.Latitude < upperLeftLat AndAlso x.Latitude > lowerRightLat AndAlso x.Longitude > upperLeftLong AndAlso x.Longitude < lowerRightLong)
            For Each item In latLonCondition
                locations.Add(New CityLocation(item.Latitude, item.Longitude, item.CityName))
            Next
            Return locations

        End Function
        ''' <summary>
        ''' Callback of the GetCities async call.
        ''' The method uses the web service response to building objects on the dynamic layer.
        ''' </summary>
        Friend Sub SetCities(list As List(Of CityLocation), request As MapItemsRequestEventArgs)
            If list.Count = 0 Then Return
            ' Shifts the cities to the current portion of the request.
            For Each cityLocation In list
                ' Shifts the city to the current portion of the request.
                cityLocation.Longitude = TryGetLongitudeMatchInRange(cityLocation.Longitude, request.UpperLeft.Longitude, request.LowerRight.Longitude)
            Next
            request.CompleteItemsRequest(list)
        End Sub

        Private Function TryGetLongitudeMatchInRange(longitude As Double, left As Double, right As Double) As Double
            If left <= longitude AndAlso longitude <= right Then Return longitude

            Dim range = mapProvider.SpatialReference.MaxLongitude - mapProvider.SpatialReference.MinLongitude

            While longitude < left
                longitude += range
            End While
            While longitude > right
                longitude -= range
            End While
            Return longitude
        End Function
    End Class
    ' << radmap-how-to-howto-wraparound-virtualization-visualizationlayer-block_3-vb
End Namespace
