Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.TileView
    Public Partial Class FeaturesFluidContentControl
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtileview-features-fluid-content-control-block_4-vb
        Private Sub RadTileView_TileStateChanged(sender As Object, e As Telerik.Windows.RadRoutedEventArgs)
            Dim item = CType(e.Source, RadTileViewItem)
            Dim fluidControl = CType(item.Content, RadFluidContentControl)
            Select Case item.TileState
                Case TileViewItemState.Maximized
                    fluidControl.State = FluidContentControlState.Large
                Case TileViewItemState.Minimized
                    fluidControl.State = FluidContentControlState.Small
                Case TileViewItemState.Restored
                    fluidControl.State = FluidContentControlState.Normal
            End Select
        End Sub
        ' << radtileview-features-fluid-content-control-block_4-vb

    End Class
End Namespace
