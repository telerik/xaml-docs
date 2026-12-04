Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System
Imports System.IO
Imports System.Windows.Input
Imports WpfApplication.SamplesCS.Map.FeaturesProvidersCustomVectorTileProvider

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersCustomVectorTileProvider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-providers-custom-vector-tile-provider-block_1-vb
        Public Class ArcGisVectorMapSource
            Inherits UriVectorTileMapSource
            Public Sub New(template As String)
                MyBase.New(template)
                UniqueId = "ArcGis Vector Map source"
            End Sub

            Protected Overrides Function GetTile(tileLevel As Integer, tilePositionX As Integer, tilePositionY As Integer) As Uri
                Dim baseUri = MyBase.GetTile(tileLevel, tilePositionX, tilePositionY)

                ' here you can add accesstoken to the Uri string if needed by the service, or any other modification
                'string uriWithTonen = baseUri.ToString() + string.Format("?token={0}", yourTokenHere);

                Return New Uri(baseUri.ToString())
            End Function
        End Class
        ' << radmap-features-providers-custom-vector-tile-provider-block_1-vb

        ' >> radmap-features-providers-custom-vector-tile-provider-block_2-vb
        Public Class CustomVectorMapSource
            Inherits UriVectorTileMapSource
            Implements IMapStreamSource
            Public Sub New(template As String)
                MyBase.New(template)
                UniqueId = "Custom Vector Map source"
            End Sub

            Public Function GetStream(tileLevel As Integer, tilePositionX As Integer, tilePositionY As Integer) As Stream Implements IMapStreamSource.GetStream
                ' create Stream with the tile image for the requested level, x and y positions
                ' return the stream object
                Return New MemoryStream()
            End Function
        End Class
        ' << radmap-features-providers-custom-vector-tile-provider-block_2-vb
    End Class
    ' >> radmap-features-providers-custom-vector-tile-provider-block_3-vb
    Public Class ArcGisVectorProvider
        Inherits VectorTileMapProvider
        Private Const template As String = "https://basemaps.arcgis.com/arcgis/rest/services/World_Basemap_v2/VectorTileServer/tile/{level}/{y}/{x}"
        Private miniMapProvider As ArcGisVectorProvider

        Public Sub New()
            PrepareSource()

            ' This method call and all related code is required only if you want to add custom commands that are displayed in the UI and change the current layout.
            ' If you don't need such customization you can omit this code.
            RegisterCommands()
        End Sub

        Public Overloads Function Clone() As Object
            Dim clonedProvider As ArcGisVectorProvider = New ArcGisVectorProvider()
            miniMapProvider = clonedProvider

            InheritCurrentSource(clonedProvider)
            InheritParameters(clonedProvider)

            Return clonedProvider
        End Function

        Private Sub PrepareSource()
            Dim source As ArcGisVectorMapSource = New ArcGisVectorMapSource(template)
            MapSources.Add(source.UniqueId, source)
            If miniMapProvider IsNot Nothing AndAlso Not miniMapProvider.MapSources.ContainsKey(source.UniqueId) Then
                miniMapProvider.MapSources.Add(source.UniqueId, source)
            End If

            TransferStylesToMapSources()
        End Sub

        Private Sub RegisterCommands()
            RegisterSetSourceCommand("topographic")
            RegisterSetSourceCommand("worldstreets")
        End Sub

        Private Sub RegisterSetSourceCommand(text As String)
            Dim description As CommandDescription = New CommandDescription() With {
    .Command = New RoutedUICommand(text, "ChangeStyleCommand", GetType(MapProviderBase)),
    .CommandParameter = text
}
            Commands.Add(description)

            Dim canExecute = New CanExecuteRoutedEventHandler(AddressOf CanExecuteChangeStyleCommand)
            Dim executeHandler = New ExecutedRoutedEventHandler(AddressOf ExecuteChangeStyleCommand)

            ' This includes the custom options also in the Map View Mode list in the UI.
            CommandBindingCollection.Add(New CommandBinding(description.Command, executeHandler, canExecute))
        End Sub

        Private Sub CanExecuteChangeStyleCommand(sender As Object, e As CanExecuteRoutedEventArgs)
            e.CanExecute = True
        End Sub

        Private Sub ExecuteChangeStyleCommand(sender As Object, e As ExecutedRoutedEventArgs)
            Dim styleName As String = TryCast(e.Parameter, String)
            Dim outputDir = AppDomain.CurrentDomain.BaseDirectory
            Dim projectDir = Path.GetFullPath(Path.Combine(outputDir, "..", "..", ".."))

            ' The file path here points to local files placed in Styles\ESRI\ location in the project directory. 
            ' In your case the location may vary so please update this code according to your needs.
            Dim styleFilePath = String.Format(projectDir & "Styles\ESRI\{0}.json", styleName)
            StyleFileSource = New Uri(styleFilePath, UriKind.Relative)
        End Sub
    End Class
    ' << radmap-features-providers-custom-vector-tile-provider-block_3-vb


End Namespace
