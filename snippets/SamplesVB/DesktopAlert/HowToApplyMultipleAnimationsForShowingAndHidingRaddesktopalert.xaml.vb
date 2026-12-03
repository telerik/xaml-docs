Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Animation
Imports System.Windows

Namespace WpfApplication.SamplesCS.DesktopAlert
    Public Partial Class HowToApplyMultipleAnimationsForShowingAndHidingRaddesktopalert
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private AnimationGroupManager As RadDesktopAlertManager

        Private Sub ApplyAnimations()
            ' >> raddesktopalert-how-to-apply-multiple-animations-for-showing-and-hiding-raddesktopalert-applying_animationgroup-vb
            Dim groupIn As AnimationGroup = New AnimationGroup()
            groupIn.Children.Add(New FadeAnimation() With {
                .Direction = AnimationDirection.In
            })
            groupIn.Children.Add(New ScaleAnimation() With {
                .Direction = AnimationDirection.In,
                .MinScale = 0.9
            })
            Dim groupOut As AnimationGroup = New AnimationGroup()
            groupOut.Children.Add(New FadeAnimation() With {
                .Direction = AnimationDirection.Out
            })
            groupOut.Children.Add(New ScaleAnimation() With {
                .Direction = AnimationDirection.Out,
                .MinScale = 0.9
            })
            AnimationGroupManager.ShowAnimation = groupIn
            AnimationGroupManager.HideAnimation = groupOut
            ' << raddesktopalert-how-to-apply-multiple-animations-for-showing-and-hiding-raddesktopalert-applying_animationgroup-vb
        End Sub
    End Class
End Namespace
