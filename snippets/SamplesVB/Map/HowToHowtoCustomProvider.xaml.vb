Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System
Imports System.Net

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToHowtoCustomProvider
        Inherits Window
        Private map As RadMap
        Public Sub New()
            Me.InitializeComponent()

            ' >> radmap-how-to-howto-custom-provider-block_5-vb
            map.Provider = New HttpsOpenStreetProvider()
            ' << radmap-how-to-howto-custom-provider-block_5-vb
        End Sub

        ' >> radmap-how-to-howto-custom-provider-block_1-vb
        Public Class MyMapProvider
            Inherits TiledProvider
            ''' <summary>
            ''' Initializes a new instance of the MyMapProvider class.
            ''' </summary>
            Public Sub New()
                MyBase.New()
                Dim source As MyMapSource = New MyMapSource()
                MapSources.Add(source.UniqueId, source)
            End Sub

            ''' <summary>
            ''' Returns the SpatialReference for the map provider.
            ''' </summary>
            Public Overrides ReadOnly Property SpatialReference As ISpatialReference
                Get
                    Return New MercatorProjection()
                End Get
            End Property
        End Class
        ' << radmap-how-to-howto-custom-provider-block_1-vb

        ' >> radmap-how-to-howto-custom-provider-block_2-vb
        Public Class MyMapSource
            Inherits TiledMapSource
            ''' <summary>
            ''' Initializes a new instance of the MyMapSource class.
            ''' </summary>
            Public Sub New()
                MyBase.New(1, 20, 256, 256)
            End Sub

            ''' <summary>
            ''' Initialize provider.
            ''' </summary>
            Public Overrides Sub Initialize()
                ' Raise provider initialized event.
                RaiseInitializeCompleted()
            End Sub

            ''' <summary>
            ''' Gets the image URI.
            ''' </summary>
            ''' <paramname="tileLevel">Tile level.</param>
            ''' <paramname="tilePositionX">Tile X.</param>
            ''' <paramname="tilePositionY">Tile Y.</param>
            ''' <returns>URI of image.</returns>
            Protected Overrides Function GetTile(tileLevel As Integer, tilePositionX As Integer, tilePositionY As Integer) As Uri
                Dim zoomLevel = MyBase.ConvertTileToZoomLevel(tileLevel)
                ' Prepare tile url somehow ...
                Dim url = CustomHelper.GetTileUrl(tileLevel, tilePositionX, tilePositionY)
                Return New Uri(url)
            End Function
        End Class
        ' << radmap-how-to-howto-custom-provider-block_2-vb
        Private Class CustomHelper
            Friend Shared Function GetTileUrl(tileLevel As Integer, tilePositionX As Integer, tilePositionY As Integer) As String
                Throw New NotImplementedException()
            End Function
        End Class
        ' >> radmap-how-to-howto-custom-provider-block_3-vb
        Public Class HttpsOpenStreetProvider
            Inherits TiledProvider
            ''' <summary>
            ''' Initializes a new instance of the MyMapProvider class.
            ''' </summary>
            Public Sub New()
                MyBase.New()
                Dim source As OsmTileMapSource = New HttpsOpenStreetMapnikSource()
                ' required as the OSM service requires a non-stock User-Agent header
                source.WebHeaders.Add(HttpRequestHeader.UserAgent, "Mozilla/5.0 (Windows NT 10.0; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/39.0.2171.71 Safari/537.36 Edge/12.0")
                MapSources.Add(source.UniqueId, source)

                SetupCommands()
            End Sub

            ''' <summary>
            ''' Returns the SpatialReference for the map provider.
            ''' </summary>
            Public Overrides ReadOnly Property SpatialReference As ISpatialReference
                Get
                    Return New MercatorProjection()
                End Get
            End Property

            Private Sub SetupCommands()
                CommandBindingCollection.Clear()

                Dim uriString = "/Telerik.Windows.Controls.DataVisualization;component/themes/road.png"

                RegisterSetSourceCommand(GetType(HttpsOpenStreetMapnikSource), LocalizationManager.GetString("MapOsmStandardCommand"), Nothing, New Uri(uriString, UriKind.RelativeOrAbsolute), Nothing, Nothing)
            End Sub
        End Class
        ' << radmap-how-to-howto-custom-provider-block_3-vb

        ' >> radmap-how-to-howto-custom-provider-block_4-vb
        Public Class HttpsOpenStreetMapnikSource
            Inherits OsmTileMapSource
            Public Sub New()
                MyBase.New("https://{prefix}.tile.openstreetmap.org/{zoom}/{x}/{y}.png")
            End Sub
        End Class
        ' << radmap-how-to-howto-custom-provider-block_4-vb


    End Class
End Namespace
