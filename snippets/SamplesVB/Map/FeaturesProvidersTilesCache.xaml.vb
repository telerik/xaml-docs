Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System
Imports System.IO

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersTilesCache
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radmap-features-providers-tiles-cache-block_4-vb
    Public Class CustomCacheStorage
        Implements ICacheStorage
        Public Function Load(fileName As String) As Stream Implements ICacheStorage.Load
            ' Load the tile using the 'fileName' as an unique identifier to retrieve the corresponding tile.
            ' Since this is a stub, return null to satisfy the method contract.
            Return Nothing
        End Function

        Public Sub LoadAsync(fileName As String, callback As Action(Of Byte())) Implements ICacheStorage.LoadAsync
            ' Load the tile (a byte array) using the 'fileName' as an unique identifier to retrieve the corresponding tile.
            ' Pass it to the callback that will be called to return a tile if it is available.

            ' callback(tile);
        End Sub

        Public Sub Save(fileName As String, expirationDate As Date, tile As Byte()) Implements ICacheStorage.Save
            ' Save the tile using:
            ' the 'fileName' as an unique identifier, 
            ' the 'expirationDate' as the date until when the tile will be cached and
            ' the 'tile' as the body of the tile image
        End Sub
    End Class
    ' << radmap-features-providers-tiles-cache-block_4-vb
End Namespace
