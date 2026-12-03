Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersBingRestMapProviderSearchLocation
        Inherits Window
        Private provider As BingRestMapProvider
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-providers-bing-rest-map-provider-search-location-block_5-vb
            Dim provider As BingRestMapProvider = New BingRestMapProvider(MapMode.Aerial, True, "Your Bing Map Key")
            Dim request As BingRestSearchLocationRequest = New BingRestSearchLocationRequest()
            request.SearchLocationOptions.UseUnstructuredQuery = True
            request.Query = "Your query"
            Me.provider.SearchLocationAsync(request)
            ' << radmap-features-providers-bing-rest-map-provider-search-location-block_5-vb
        End Sub

        ' >> radmap-features-providers-bing-rest-map-provider-search-location-block_2-vb

        Private Sub bingMap_MapMouseClick(sender As Object, eventArgs As MapMouseRoutedEventArgs)
            GetSearchData(eventArgs.Location)
        End Sub
        Private Sub GetSearchData(location As Location)
            ' Build location request.
            Dim request As BingRestSearchLocationRequest = New BingRestSearchLocationRequest()
            request.Query = location.ToString()
            ' Call the location service.            
            Me.restProvider.SearchLocationAsync(request)
        End Sub
        Private Sub restProvider_SearchLocationCompleted(sender As Object, e As BingRestSearchLocationCompletedEventArgs)
            For Each location In e.Locations
                MessageBox.Show(String.Format("Address: {0}", location.Address.FormattedAddress))
            Next
        End Sub
        Private Sub restProvider_SearchLocationError(sender As Object, e As BingRestSearchLocationErrorEventArgs)
            Call MessageBox.Show(e.Error.ToString())
        End Sub
        ' << radmap-features-providers-bing-rest-map-provider-search-location-block_2-vb

        Public Partial Class MainWindow
            Inherits Window
            Private myMap As RadMap
            Private restProvider As BingRestMapProvider

            ' >> radmap-features-providers-bing-rest-map-provider-search-location-block_4-vb

            Public Sub New()
                AddHandler myMap.Loaded, AddressOf Map_Loaded
            End Sub

            Private Sub Map_Loaded(sender As Object, e As RoutedEventArgs)
                ' Build location request.
                Dim data As BingRestSearchLocationRequest = New BingRestSearchLocationRequest()
                data.Query = "162 South Avenue, Bloomington, MN 55425"
                ' Call the location service.    
                restProvider.SearchLocationAsync(data)
            End Sub

            Private Sub restProvider_SearchLocationCompleted(sender As Object, e As BingRestSearchLocationCompletedEventArgs)
                Dim bbox = e.Locations(0).BoundingBox
                Dim rect As LocationRect = New LocationRect(New Location(bbox(2), bbox(1)), New Location(bbox(0), bbox(3)))
                myMap.SetView(rect)
                For Each location In e.Locations
                    Dim coordinates = location.GeocodePoints(0).Coordinates
                    Dim latitude = coordinates(0)
                    Dim longitude = coordinates(1)
                    MessageBox.Show(String.Format("Longitude: {0}, Latitude: {1}, Address: {2}", longitude, latitude, location.Address.FormattedAddress))
                Next
            End Sub

            Private Sub restProvider_SearchLocationError(sender As Object, e As BingRestSearchLocationErrorEventArgs)
                Call MessageBox.Show(e.Error.ToString())
            End Sub
            ' << radmap-features-providers-bing-rest-map-provider-search-location-block_4-vb
        End Class




    End Class
End Namespace
