Imports System.Windows
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.Virtualgrid
    Public Partial Class StylingAndAppearanceConditionalStyling
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radvirtualgrid-styling-and-appearance-conditional-styling-block_1-vb
        Private Sub VirtualGrid_OverlayBrushesNeeded(sender As Object, e As Telerik.Windows.Controls.VirtualGrid.OverlayBrushesEventArgs)
            e.Brushes.Add(Brushes.Red)
            e.Brushes.Add(Brushes.Yellow)
        End Sub
        ' << radvirtualgrid-styling-and-appearance-conditional-styling-block_1-vb

        ' >> radvirtualgrid-styling-and-appearance-conditional-styling-block_2-vb
        Private Sub VirtualGrid_CellDecorationsNeeded(sender As Object, e As Telerik.Windows.Controls.VirtualGrid.CellDecorationEventArgs)
            If e.ColumnIndex Mod 2 = 0 Then
                e.Background = Brushes.Red
            Else
                e.Background = Brushes.Yellow
                e.Foreground = Brushes.Red
                e.CellTextAlignment = TextAlignment.Right
            End If
        End Sub
        ' << radvirtualgrid-styling-and-appearance-conditional-styling-block_2-vb

    End Class
End Namespace
