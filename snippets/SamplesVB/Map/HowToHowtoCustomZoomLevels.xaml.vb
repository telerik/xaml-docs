Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToHowtoCustomZoomLevels
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        ' >> radmap-how-to-howto-custom-zoom-levels-block_2-vb

        Private Const ImagePathFormat As String = "/Map;component/Silverlight/CustomCommands/Images/{0}.png"
        Private provider As AzureMapProvider

        Public Sub SetMap()
            provider = New AzureMapProvider() With {
                .SubscriptionKey = "Your Subscription Key"
            }
            Me.RadMap1.Provider = provider
            AddHandler Me.RadMap1.InitializeCompleted, New EventHandler(AddressOf RadMap1_InitializeCompleted)
        End Sub

        Private Sub RadMap1_InitializeCompleted(sender As Object, e As EventArgs)
            ' remove the default zoom levels
            Me.RadMap1.MapZoomBar.Commands.Clear()
            AddCustomZoomAction(15, "Downtown")
            AddCustomZoomAction(18, "Neighborhood")
            AddCustomZoomAction(20, "Block")
        End Sub
        Private Sub AddCustomZoomAction(zoomLevel As Integer, label As String)
            Dim imagePath = String.Format(ImagePathFormat, label)
            Me.RadMap1.MapZoomBar.RegisterSetZoomLevelCommand(zoomLevel, label, TryCast(Me.LayoutRoot.Resources("CustomCommandDataTemplate"), DataTemplate), New Uri(imagePath, UriKind.RelativeOrAbsolute))
        End Sub
        ' << radmap-how-to-howto-custom-zoom-levels-block_2-vb

    End Class
End Namespace
