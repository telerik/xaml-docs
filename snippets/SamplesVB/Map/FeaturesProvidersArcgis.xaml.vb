Imports System.Net
Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersArcgis
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-providers-arcgis-block_2-vb
            Dim provider As ArcGisMapProvider = New ArcGisMapProvider()
            provider.Mode = ArcGisMapMode.Physical
            Me.radMap.Provider = provider
            ' << radmap-features-providers-arcgis-block_2-vb
        End Sub


        Public Sub TestApp()
            ' >> radmap-features-providers-arcgis-block_3-vb
            ' ArcGis rest services require TLS 1.2 protocol.
            ServicePointManager.SecurityProtocol = CType(3072, SecurityProtocolType)
            ' << radmap-features-providers-arcgis-block_3-vb
        End Sub

    End Class
End Namespace
