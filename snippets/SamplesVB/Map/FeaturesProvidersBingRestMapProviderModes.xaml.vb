Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersBingRestMapProviderModes
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-providers-bing-rest-map-provider-modes-block_3-vb
            Me.bingRestMapProvider.Commands.RemoveAt(0)
            ' << radmap-features-providers-bing-rest-map-provider-modes-block_3-vb
        End Sub


        Public Sub TestMainWindow()
            ' >> radmap-features-providers-bing-rest-map-provider-modes-block_2-vb
            Me.bingRestMapProvider.RegisterSetSourceCommand(MapMode.CanvasGray, LocalizationManager.GetString("MapCanvasGrayCommand"))
            ' << radmap-features-providers-bing-rest-map-provider-modes-block_2-vb
        End Sub




    End Class
End Namespace
