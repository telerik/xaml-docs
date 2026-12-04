Imports System.Windows

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesMiniMap
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-mini-map-block_2-vb
        Private Const MiniMapWidthScaleFactor As Double = 0.15
        Private Const MiniMapHeightScaleFactor As Double = 0.2

        Private Sub MapSizeChanged(sender As Object, e As SizeChangedEventArgs)
            Me.MiniMap1.Width = e.NewSize.Width * MiniMapWidthScaleFactor
            Me.MiniMap1.Height = e.NewSize.Height * MiniMapHeightScaleFactor
        End Sub
        ' << radmap-features-mini-map-block_2-vb

    End Class
End Namespace
