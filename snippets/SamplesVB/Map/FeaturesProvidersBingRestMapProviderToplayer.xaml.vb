Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersBingRestMapProviderToplayer
        Inherits Window
        Private radMap As RadMap
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-providers-bing-rest-map-provider-toplayer-block_1-vb
            Dim bingRestMapProvider As BingRestMapProvider = New BingRestMapProvider()
            bingRestMapProvider.ApplicationId = "Bing_Map_Key"
            bingRestMapProvider.Mode = MapMode.AerialOnDemand
            bingRestMapProvider.TopLayer = BingTopLayer.TrafficFlow Or BingTopLayer.Background

            radMap.Provider = bingRestMapProvider
            ' << radmap-features-providers-bing-rest-map-provider-toplayer-block_1-vb
        End Sub



    End Class
End Namespace
