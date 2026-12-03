Imports System.Windows
Imports System.Windows.Media.Effects
Imports Telerik.Windows.Controls.TransitionEffects
Imports Telerik.Windows.Controls.TransitionControl

Namespace WpfApplication.SamplesCS.TransitionControl
    Public Partial Class HowToRadtransitionCreateCustomTransitions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TransitionControl.Scenario1
    ' >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_1-vb
    Public Class CircleRevealTransitionEffect
        Inherits BaseTransitionEffect
        Protected Overrides Function LoadShader() As PixelShader
            Return New PixelShader()
        End Function
    End Class
    ' << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_1-vb
End Namespace

Namespace WpfApplication.SamplesCS.TransitionControl.Scenario2
    ' >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_2-vb
    Public Class CircleRevealTransitionEffect
        Inherits BaseTransitionEffect
        Protected Overrides Function LoadShader() As PixelShader
            Dim pixelShader As PixelShader = New PixelShader()
            pixelShader.UriSource = PackUri(Of CircleRevealTransitionEffect)("CustomTransitions/CircleRevealTransitionEffect.ps")
            Return pixelShader
        End Function
    End Class
    ' << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_2-vb
End Namespace

Namespace WpfApplication.SamplesCS.TransitionControl.Scenario3
    Public Class ShaderTransitionProvider
    End Class

    ' >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_3-vb
    Public Class CircleRevealTransition
        Inherits ShaderTransitionProvider
    End Class
    ' << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_3-vb
End Namespace

Namespace WpfApplication.SamplesCS.TransitionControl.Scenario4

    ' >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_4-vb
    Public Class CircleRevealTransition
        Inherits ShaderTransitionProvider
        Protected Overrides Function CreateTransitionEffect() As TransitionEffect
            Return New Scenario2.CircleRevealTransitionEffect()
        End Function
    End Class
    ' << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_4-vb
End Namespace

Namespace WpfApplication.SamplesCS.TransitionControl.Scenario56
    Public Partial Class CircleRevealTransitionEffect
        Inherits BaseTransitionEffect
        Protected Overrides Function LoadShader() As PixelShader
            Return New PixelShader()
        End Function

        ' >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_5-vb
        Public Shared ReadOnly FuzzyAmountProperty As DependencyProperty = DependencyProperty.Register("FuzzyAmount", GetType(Double), GetType(CircleRevealTransitionEffect), New PropertyMetadata(0.1, PixelShaderConstantCallback(1)))
        Public Property FuzzyAmount As Double
            Get
                Return GetValue(FuzzyAmountProperty)
            End Get
            Set(value As Double)
                SetValue(FuzzyAmountProperty, value)
            End Set
        End Property
        ' << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_5-vb

        ' >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_6-vb
        Public Sub New()
            UpdateShaderValue(FuzzyAmountProperty)
        End Sub
        ' << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_6-vb
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.TransitionControl.Scenario78

    Public Class CircleRevealTransition
        Inherits MyBaseTransitionEffect
        ' >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_7-vb
        Public Property FuzzyAmount As Double
        ' << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_7-vb

        ' >> radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_8-vb
        Protected Overrides Function CreateTransitionEffect() As ShaderEffect
            Dim effect As Scenario56.CircleRevealTransitionEffect = New Scenario56.CircleRevealTransitionEffect()
            effect.FuzzyAmount = FuzzyAmount
            Return effect
        End Function
        ' << radtransitioncontrol-how-to-radtransition-create-custom-transitions-block_8-vb
    End Class
    Public Class MyBaseTransitionEffect
        Protected Overridable Function CreateTransitionEffect() As ShaderEffect
            Return Nothing
        End Function
    End Class
End Namespace
