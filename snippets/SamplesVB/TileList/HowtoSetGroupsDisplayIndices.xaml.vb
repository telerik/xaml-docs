Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.TileList
    Public Partial Class HowtoSetGroupsDisplayIndices
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtilelist-howto-set-groups-display-indices-block_4-vb
        Private Sub OnAutoGeneratingTile(sender As Object, e As AutoGeneratingTileEventArgs)
            Dim item = TryCast(e.Tile.DataContext, Employee)
            If item.Occupation.Contains("Manager") Then
                e.Tile.Group.DisplayIndex = 0
                e.Tile.Group.Header = "Managers"
            End If
        End Sub
        ' << radtilelist-howto-set-groups-display-indices-block_4-vb

    End Class
    Friend Class Employee
        Private _Occupation As System.Collections.Generic.List(Of String)

        Public Property Occupation As List(Of String)
            Get
                Return _Occupation
            End Get
            Friend Set(value As List(Of String))
                _Occupation = value
            End Set
        End Property
    End Class
End Namespace
