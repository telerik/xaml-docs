Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Animation
Imports System.Windows

Namespace WpfApplication.SamplesCS.Expander
    Public Partial Class HowtoAnimation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radExpander As RadExpander = New RadExpander()

        Private Sub Block2Method()
            ' >> radexpander-howto-animation-example_2_disabling_animation_in_code-vb
            AnimationManager.SetIsAnimationEnabled(radExpander, False)
            ' << radexpander-howto-animation-example_2_disabling_animation_in_code-vb
        End Sub
    End Class
End Namespace
