Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.RadialMenu
    Public Partial Class FeaturesConfiguration
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetAnimationSpeedFactor()
            ' >> radradialmenu-features-configuration-block_5-vb
            RadRadialMenu.AnimationSpeedFactor = 1.2R
            ' << radradialmenu-features-configuration-block_5-vb
        End Sub

    End Class
End Namespace
