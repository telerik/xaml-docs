Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Linq

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesChangingTheViewport
        Inherits Window
        Private RadMap As RadMap
        Public Sub New()
            Me.InitializeComponent()
            ' >> radmap-features-changing-the-viewport-block_1-vb
            RadMap.Zoom = 4.5
            RadMap.Center = New Location(30, 65)
            ' << radmap-features-changing-the-viewport-block_1-vb
        End Sub



        ' >> radmap-features-changing-the-viewport-block_2-vb
        Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
            Dim usaCoordinates As LocationRect = New LocationRect(New Location(50, -120), New Location(30, -70))

            RadMap.SetView(usaCoordinates, True)
        End Sub
        ' << radmap-features-changing-the-viewport-block_2-vb
        Friend Class WrapClass
            Private RadMap As RadMap

            ' >> radmap-features-changing-the-viewport-block_3-vb
            Private Sub RadButton_Click(sender As Object, e As RoutedEventArgs)
                Dim usaCoordinates As LocationRect = New LocationRect(New Location(50, -120), New Location(30, -70))

                RadMap.SetView(usaCoordinates, 300)
            End Sub
            ' << radmap-features-changing-the-viewport-block_3-vb
        End Class
        Private visualizationLayer As VisualizationLayer
        ' >> radmap-features-changing-the-viewport-block_4-vb
        Private Sub SetBestView()
            Dim rect As LocationRect = visualizationLayer.GetBestView(visualizationLayer.Items.Cast(Of Object)())

            RadMap.SetView(rect, 300)
        End Sub
        ' << radmap-features-changing-the-viewport-block_4-vb

    End Class
End Namespace
