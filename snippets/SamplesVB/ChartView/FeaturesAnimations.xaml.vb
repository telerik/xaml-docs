Imports Telerik.Charting
Imports System.Windows
Imports Telerik.Windows.Controls.ChartView
Imports Telerik.Windows.Controls.Animation

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesAnimations
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radchartview-features-animations-example_8_custom_point_animation-vb
    Public Class CustomAnimation
        Inherits ChartAnimationBase
        Protected Overrides Function BuildPointAnimation(visual As FrameworkElement, point As DataPoint, plotAreaClip As RadRect) As RadAnimation
            Dim g As AnimationGroup = New AnimationGroup()
            g.Children.Add(New FadeAnimation())
            Dim moveAnimation As MoveAnimation = New MoveAnimation() With {
    .Duration = Duration,
    .Easing = Easing
}
            Dim width = plotAreaClip.Right - point.LayoutSlot.X
            Dim height = plotAreaClip.Bottom - point.LayoutSlot.Y
            Call MoveAnimation.SetOldPosition(visual, New Point(width, height))
            Call MoveAnimation.SetCurrentPosition(visual, New Point(0, 0))
            g.Children.Add(moveAnimation)
            Return g
        End Function
    End Class
    ' << radchartview-features-animations-example_8_custom_point_animation-vb
End Namespace
