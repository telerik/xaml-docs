Imports System
Imports System.Windows
Imports Telerik.Windows.Controls.TransitionEffects

Namespace WpfApplication.SamplesCS.FluidContentControl
    Public Partial Class Transitions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radfluidcontentcontrol-transitions-example_2_setting_transition_in_code-vb
            Me.radFluidContentControl.Transition = New MotionBlurredZoomTransition()
            Me.radFluidContentControl.TransitionDuration = TimeSpan.FromMilliseconds(500)
            ' << radfluidcontentcontrol-transitions-example_2_setting_transition_in_code-vb
        End Sub

    End Class
End Namespace
