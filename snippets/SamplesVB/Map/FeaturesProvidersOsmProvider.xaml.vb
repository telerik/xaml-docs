Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersOsmProvider
        Inherits Window

        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-providers-osm-provider-block_3-vb
            Dim openStreetMap As OpenStreetMapProvider = New OpenStreetMapProvider("your-api-key")
            Me.radMap.Provider = openStreetMap
            ' << radmap-features-providers-osm-provider-block_3-vb
        End Sub



        ' >> radmap-features-providers-osm-provider-block_6-vb
        Private openStreeMapProvider As OpenStreetMapProvider = New OpenStreetMapProvider("your-api-key") With {
    .StandardModeUserAgent = "your custom user agent string"
}
        ' << radmap-features-providers-osm-provider-block_6-vb

    End Class
End Namespace
