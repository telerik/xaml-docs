Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersBingRestMapProviderBingMapRest
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-providers-bing-rest-map-provider-bing-map-rest-block_2-vb
            Dim bingMap As BingRestMapProvider = New BingRestMapProvider(MapMode.Aerial, True, "Bing_Map_Key")
            Me.radMap.Provider = bingMap
            ' << radmap-features-providers-bing-rest-map-provider-bing-map-rest-block_2-vb
        End Sub



    End Class
End Namespace
