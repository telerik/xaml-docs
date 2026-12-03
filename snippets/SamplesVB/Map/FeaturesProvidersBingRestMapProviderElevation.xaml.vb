Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.Map
Imports System.Collections.ObjectModel
Imports System.Linq

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesProvidersBingRestMapProviderElevation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


        Public Class TestMainWindow
            Private myMap As RadMap
            Private restProvider As BingRestMapProvider
            Private visualizationLayer As VisualizationLayer
            ' >> radmap-features-providers-bing-rest-map-provider-elevation-block_2-vb
            Private models As ObservableCollection(Of ElevationModel) = New ObservableCollection(Of ElevationModel)()
            Public Sub New()
                myMap.Center = New Location(46.9481529297053, 10.9671020507813)
                myMap.ZoomLevel = 13
                models.Add(New ElevationModel() With {
                    .ModelLocation = New Location(46.9421687679625, 10.9677565097809)
                })
                models.Add(New ElevationModel() With {
                    .ModelLocation = New Location(46.9189765706718, 10.9194660186768)
                })
                models.Add(New ElevationModel() With {
                    .ModelLocation = New Location(46.923684692032, 10.921847820282)
                })
                models.Add(New ElevationModel() With {
                    .ModelLocation = New Location(46.968539, 11.008300)
                })
                models.Add(New ElevationModel() With {
                    .ModelLocation = New Location(46.9774489498581, 10.9834121062829)
                })

                Dim request As BingRestElevationRequest = New BingRestElevationRequest()
                request.HeightsType = BingRestElevationHeightsType.SeaLevel
                request.ElevationType = BingRestElevationRequestType.List
                request.Points = models.[Select](Function(x) x.ModelLocation).ToList()
                restProvider.CalculateElevationAsync(request)
            End Sub

            Private Sub BingRestMapProvider_CalculateElevationCompleted(sender As Object, e As BingRestElevationCompletedEventArgs)
                For i = 0 To e.Elevations(0).Elevations.Count() - 1
                    models(i).ElevationHeight = e.Elevations(0).Elevations(i)
                Next
                visualizationLayer.ItemsSource = models
            End Sub

            Private Sub BingRestMapProvider_CalculateElevationError(sender As Object, e As BingRestCalculateElevationErrorEventArgs)
                Call MessageBox.Show(e.Error.ToString())
            End Sub
        End Class
        Public Class ElevationModel
            Public Property ModelLocation As Location
            Public Property ElevationHeight As Double
        End Class

        ' << radmap-features-providers-bing-rest-map-provider-elevation-block_2-vb
        Private Sub BingRestMapProvider_CalculateElevationCompleted(sender As Object, e As BingRestElevationCompletedEventArgs)

        End Sub

        Private Sub BingRestMapProvider_CalculateElevationError(sender As Object, e As BingRestCalculateElevationErrorEventArgs)

        End Sub
    End Class
End Namespace
