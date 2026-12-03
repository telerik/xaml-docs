Imports System
Imports System.Windows

Namespace WpfApplication.SamplesCS.TileView
    Public Partial Class FeaturesAnimation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtileview-features-animation-block_3-vb
            Me.tileView.ReorderingDuration = TimeSpan.FromSeconds(2)
            ' << radtileview-features-animation-block_3-vb
        End Sub



    End Class
End Namespace
