Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Linq

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class HowToSetTheBestViewForTheInformationlayer
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private radMap As RadMap = New RadMap()
        Private informationLayer As InformationLayer = New InformationLayer()
        ' >> radmap-how-to-set-the-best-view-for-the-informationlayer-block_1-vb
        Private Sub SetBestView()
            Dim rect As LocationRect = informationLayer.GetBestView(informationLayer.Items.Cast(Of Object)())
            rect.MapControl = radMap
            radMap.Center = rect.Center
            radMap.ZoomLevel = rect.ZoomLevel
        End Sub
        ' << radmap-how-to-set-the-best-view-for-the-informationlayer-block_1-vb

    End Class
End Namespace
