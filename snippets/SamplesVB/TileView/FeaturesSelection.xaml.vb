Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel

Namespace WpfApplication.SamplesCS.TileView
    Public Partial Class FeaturesSelection
        Inherits Window
        Public Sub New()
            ' >> radtileview-features-selection-block_6-vb
            ' Getting the selection

            ' Setting the selection. Selecting the first item in the Items collection of the control
            ' << radtileview-features-selection-block_6-vb
            Me.InitializeComponent()

        End Sub
        Private Sub Wrapper22()
            ' >> radtileview-features-selection-block_4-vb
            ' Getting the selection
            Dim selectedItem As Object = Me.radTileView.SelectedItem

            ' Setting the selection. Selecting the first item in the Items collection of the control
            Me.radTileView.SelectedItem = Me.radTileView.Items(0)
            ' << radtileview-features-selection-block_4-vb
        End Sub
        ' >> radtileview-features-selection-block_9-xaml

        Public Sub SetWindowDataContext()
            Me.InitializeComponent()
            DataContext = New MainViewModel()
        End Sub

        '<< radtileview-features-selection-block_9-xaml


        ' >> radtileview-features-selection-block_8-vb
        Public Class MainViewModel
            Inherits ViewModelBase
            Private selectedItemField As TileInfo
            Public Property SelectedItem As TileInfo
                Get
                    Return selectedItemField
                End Get
                Set(value As TileInfo)
                    If selectedItemField IsNot value Then
                        selectedItemField = value
                        OnPropertyChanged("SelectedItem")
                    End If
                End Set
            End Property

            Public Property Tiles As ObservableCollection(Of TileInfo)

            Public Sub New()
                Tiles = New ObservableCollection(Of TileInfo)()
                For i = 0 To 5
                    Tiles.Add(New TileInfo() With {
                        .Header = "Tile " & i.ToString(),
                        .Content = "Tile Content " & i.ToString()
                    })
                Next

                SelectedItem = Tiles(0)
            End Sub
        End Class

        Public Class TileInfo
            Public Property Header As String
            Public Property Content As String
        End Class
        ' << radtileview-features-selection-block_8-vb

        Private Sub Wrapper()
            ' >> radtileview-features-selection-block_6-vb
            ' Getting the selection
            Dim selectedItem As Object = Me.radTileView.SelectedItems(0)

            ' Setting the selection. Selecting the first item in the Items collection of the control
            Me.radTileView.SelectedItems.Add(Me.radTileView.Items(0))
            ' << radtileview-features-selection-block_6-vb
        End Sub
    End Class
End Namespace
