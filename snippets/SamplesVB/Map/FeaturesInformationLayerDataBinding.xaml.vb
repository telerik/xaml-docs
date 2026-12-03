Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.Map
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesInformationLayerDataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-information-layer-data-binding-block_2-vb
        Public Sub DataBindingSample()
            Me.InitializeComponent()
            AddHandler Me.radMap1.InitializeCompleted, AddressOf Me.radMap_InitializeCompleted
        End Sub
        Private Sub radMap_InitializeCompleted(sender As Object, e As EventArgs)
            Me.informationLayer1.ItemsSource = GetMapData()
        End Sub
        ' << radmap-features-information-layer-data-binding-block_2-vb

        ' >> radmap-features-information-layer-data-binding-block_4-vb
        Public Class MapItem
            Public Sub New(caption As String, location As Location, baseZoomLevel As Double, zoomRange As ZoomRange)
                Me.Caption = caption
                Me.Location = location
                Me.BaseZoomLevel = baseZoomLevel
                Me.ZoomRange = zoomRange
            End Sub
            Public Property Caption As String
            Public Property Location As Location
            Public Property BaseZoomLevel As Double
            Public Property ZoomRange As ZoomRange
        End Class
        ' << radmap-features-information-layer-data-binding-block_4-vb

        ' >> radmap-features-information-layer-data-binding-block_5-vb
        Private Function GetMapData() As ObservableCollection(Of MapItem)
            Dim data As ObservableCollection(Of MapItem) = New ObservableCollection(Of MapItem)()
            data.Add(New MapItem("Sofia", New Location(42.6957539183824, 23.3327663758679), 5, New ZoomRange(5, 12)))
            data.Add(New MapItem("Plovdiv", New Location(42.1429369264591, 24.7498095849434), 5, New ZoomRange(5, 12)))
            data.Add(New MapItem("Burgas", New Location(42.5131732087098, 27.4611884843576), 5, New ZoomRange(5, 12)))
            data.Add(New MapItem("Varna", New Location(43.2073941930888, 27.9275176988258), 5, New ZoomRange(5, 12)))
            Return data
        End Function
        ' << radmap-features-information-layer-data-binding-block_5-vb

    End Class
End Namespace
