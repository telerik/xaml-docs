Imports Telerik.Windows.Controls
Imports System.Windows
Imports System

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesTimerulerConversion
        Inherits Window
        Private GanttView As RadGanttView

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub FirstMethod()
            ' >> radganttview-features-timeruler-conversion-block_1-vb
            Dim pixelsWidth As Double = 760
            Dim maxTicks = GanttView.VisibleRange.End.Subtract(GanttView.VisibleRange.Start).Ticks / pixelsWidth
            GanttView.PixelLength = TimeSpan.FromTicks(maxTicks)
            ' << radganttview-features-timeruler-conversion-block_1-vb
        End Sub

        Private Sub SecondMethod()
            ' >> radganttview-features-timeruler-conversion-block_2-vb
            Dim maxTicks = GanttView.PixelLength.Ticks
            Dim pixels = GanttView.VisibleRange.End.Subtract(GanttView.VisibleRange.Start).Ticks / maxTicks
            ' << radganttview-features-timeruler-conversion-block_2-vb
        End Sub
    End Class
End Namespace
