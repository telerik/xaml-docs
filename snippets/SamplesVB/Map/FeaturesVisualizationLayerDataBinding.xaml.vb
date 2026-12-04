Imports System.Windows
Imports System.ComponentModel
Imports Telerik.Windows.Controls.Map
Imports System
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerDataBinding
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-visualization-layer-data-binding-block_1-vb
        Public Class MapItem
            Implements INotifyPropertyChanged, INotifyLocationChanged
            Private baseZoomLevelField As Double = Double.NaN
            Private captionField As String = String.Empty
            Private locationField As Location = Location.Empty
            Private zoomRangeField As ZoomRange = ZoomRange.Empty

            Public Sub New(caption As String, location As Location, baseZoomLevel As Double, zoomRange As ZoomRange)
                Me.Caption = caption
                Me.Location = location
                Me.BaseZoomLevel = baseZoomLevel
                Me.ZoomRange = zoomRange
            End Sub

            Public Event LocationChanged As EventHandler(Of LocationChangedEventArgs) Implements INotifyLocationChanged.LocationChanged

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Public Property BaseZoomLevel As Double
                Get
                    Return baseZoomLevelField
                End Get
                Set(value As Double)
                    baseZoomLevelField = value
                    OnPropertyChanged("BaseZoomLevel")
                End Set
            End Property

            Public Property Caption As String
                Get
                    Return captionField
                End Get

                Set(value As String)
                    captionField = value
                    OnPropertyChanged("Caption")
                End Set
            End Property

            Public Property Location As Location
                Get
                    Return locationField
                End Get

                Set(value As Location)
                    Dim oldLocation = locationField
                    locationField = value
                    OnPropertyChanged("Location")
                    OnLocationChanged(oldLocation, locationField)
                End Set
            End Property

            Public Property ZoomRange As ZoomRange
                Get
                    Return zoomRangeField
                End Get

                Set(value As ZoomRange)
                    zoomRangeField = value
                    OnPropertyChanged("ZoomRange")
                End Set
            End Property

            Private Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub

            Public Sub OnLocationChanged(oldLocation As Location, newLocation As Location)
                RaiseEvent LocationChanged(Me, New LocationChangedEventArgs(oldLocation, newLocation))
            End Sub
        End Class
        ' << radmap-features-visualization-layer-data-binding-block_1-vb


        ' >> radmap-features-visualization-layer-data-binding-block_3-vb

        Public Sub SetItemsSource()
            Me.visualizationLayer.ItemsSource = GetMapData()
        End Sub

        Private Function GetMapData() As ObservableCollection(Of MapItem)
            Dim data As ObservableCollection(Of MapItem) = New ObservableCollection(Of MapItem)()

            data.Add(New MapItem("Sofia", New Location(42.6957539183824, 23.3327663758679), 8, New ZoomRange(5, 12)))

            data.Add(New MapItem("Plovdiv", New Location(42.1429369264591, 24.7498095849434), 8, New ZoomRange(5, 12)))

            data.Add(New MapItem("Burgas", New Location(42.5131732087098, 27.4611884843576), 8, New ZoomRange(5, 12)))

            data.Add(New MapItem("Varna", New Location(43.2073941930888, 27.9275176988258), 8, New ZoomRange(5, 12)))
            Return data
        End Function

        ' << radmap-features-visualization-layer-data-binding-block_3-vb

    End Class
End Namespace
