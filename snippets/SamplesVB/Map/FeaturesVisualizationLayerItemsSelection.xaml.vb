Imports System.Windows
Imports System.ComponentModel
Imports System.Windows.Media
Imports Telerik.Windows.Controls.Map
Imports System
Imports System.Windows.Controls
Imports System.Collections.ObjectModel
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.Map
    Public Partial Class FeaturesVisualizationLayerItemsSelection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radmap-features-visualization-layer-items-selection-block_2-vb
        Public Class MapItem
            Implements INotifyPropertyChanged
            Private Shared RegularBrush As SolidColorBrush = New SolidColorBrush(Colors.Green)
            Private Shared SelectedBrush As SolidColorBrush = New SolidColorBrush(Colors.Red)

            Private captionField As String = String.Empty
            Private locationField As Location = Location.Empty
            Private isSelectedField As Boolean = False
            Private backgroundField As SolidColorBrush = RegularBrush

            Public Sub New(caption As String, location As Location)
                Me.Caption = caption
                Me.Location = location
            End Sub

            Public Event PropertyChanged As PropertyChangedEventHandler Implements INotifyPropertyChanged.PropertyChanged

            Public Property Background As SolidColorBrush
                Get
                    Return backgroundField
                End Get

                Set(value As SolidColorBrush)
                    backgroundField = value
                    OnPropertyChanged("Background")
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

            Public Property IsSelected As Boolean
                Get
                    Return isSelectedField
                End Get

                Set(value As Boolean)
                    isSelectedField = value
                    Background = If(isSelectedField, SelectedBrush, RegularBrush)
                    OnPropertyChanged("IsSelected")
                End Set
            End Property

            Public Property Location As Location
                Get
                    Return locationField
                End Get

                Set(value As Location)
                    locationField = value
                    OnPropertyChanged("Location")
                End Set
            End Property

            Private Sub OnPropertyChanged(propertyName As String)
                RaiseEvent PropertyChanged(Me, New PropertyChangedEventArgs(propertyName))
            End Sub
        End Class
        ' << radmap-features-visualization-layer-items-selection-block_2-vb

        ' >> radmap-features-visualization-layer-items-selection-block_4-vb

        Private rnd As Random = New Random()

        Public Sub SelectLocations()
            Dim usa As LocationRect = New LocationRect(New Location(50, -120), New Location(30, -70))
            Me.visualizationLayer.ItemsSource = GeneratePoiCollection(50, usa)
        End Sub

        Private Sub GenerateMapItem(data As ObservableCollection(Of MapItem), location As Location, index As Integer)
            Dim poi As MapItem = New MapItem(String.Format("Item {0}", index), location)

            data.Add(poi)
        End Sub

        Private Function GeneratePoiCollection(count As Integer, region As LocationRect) As ObservableCollection(Of MapItem)
            Dim data As ObservableCollection(Of MapItem) = New ObservableCollection(Of MapItem)()

            For i = 0 To count - 1
                Dim baseLocation As Location = New Location(region.North - rnd.NextDouble() * region.GeoSize.Height, region.West + rnd.NextDouble() * region.GeoSize.Width)
                GenerateMapItem(data, baseLocation, i)
            Next

            Return data
        End Function

        Private Sub LayerSelectionChanged(sender As Object, e As SelectionChangedEventArgs)
            If e.RemovedItems IsNot Nothing Then
                For Each item As MapItem In e.RemovedItems
                    item.IsSelected = False
                Next
            End If

            If e.AddedItems IsNot Nothing Then
                For Each item As MapItem In e.AddedItems
                    item.IsSelected = True
                Next
            End If
        End Sub

        ' << radmap-features-visualization-layer-items-selection-block_4-vb

        ' >> radmap-features-visualization-layer-items-selection-block_7-vb
        Private Sub ShowSelectedItems(sender As Object, e As RoutedEventArgs)
            Dim condition As String = Me.filter.Text.Trim()
            Dim minSqkm As Double
            If Double.TryParse(condition, minSqkm) Then
                Dim itemsToSelect As IEnumerable(Of Object) = From item In Me.visualizationLayer.Items Where CDbl(item.ExtendedData.GetValue("SQKM")) > minSqkm * 1000R Select item
                Me.visualizationLayer.Select(itemsToSelect, True)
            End If
        End Sub

        Private Sub ReverseSelection(sender As Object, e As RoutedEventArgs)
            Me.visualizationLayer.ReverseSelection(Me.visualizationLayer.Items)
        End Sub
        ' << radmap-features-visualization-layer-items-selection-block_7-vb

    End Class
End Namespace
