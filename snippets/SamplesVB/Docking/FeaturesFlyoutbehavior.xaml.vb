Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.Docking
Imports System.Windows

Namespace WpfApplication.SamplesCS.Docking
    Public Partial Class FeaturesFlyoutbehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> raddocking-features-flyoutbehavior-example_2_custom_flyout_behavior-vb
    Public Class AnimatedFlyoutBehavior
        Implements IFlyoutBehavior
        Private Sub OnPaneActivated(host As IFlyoutHost, targetPane As RadPane) Implements IFlyoutBehavior.OnPaneActivated
            host.SetSelectedPane(targetPane)
            If host.CurrentState = FlyoutState.Closed Then
                host.StartOpenAnimation()
            End If
        End Sub

        Private Sub OnPaneDeactivated(host As IFlyoutHost, targetPane As RadPane) Implements IFlyoutBehavior.OnPaneDeactivated
            Dim selectedPane = host.SelectedPane
            If selectedPane IsNot Nothing AndAlso Not selectedPane.IsActive AndAlso host.CurrentState = FlyoutState.Opened Then
                host.StartCloseAnimation()
            End If
        End Sub

        Private Sub OnPaneMouseLeftButtonDown(host As IFlyoutHost, targetPane As RadPane) Implements IFlyoutBehavior.OnPaneMouseLeftButtonDown
            If host.CurrentState <> FlyoutState.Opened Then
                host.StartOpenAnimation()
            Else
                host.StartCloseAnimation()
            End If
        End Sub

        Private Sub OnMouseEnter(host As IFlyoutHost, targetPane As RadPane) Implements IFlyoutBehavior.OnMouseEnter
        End Sub

        Private Sub OnMouseLeave(host As IFlyoutHost) Implements IFlyoutBehavior.OnMouseLeave
        End Sub

        Private Sub OnOpeningTimerTimeout(host As IFlyoutHost) Implements IFlyoutBehavior.OnOpeningTimerTimeout
        End Sub

        Private Sub OnClosingTimerTimeout(host As IFlyoutHost) Implements IFlyoutBehavior.OnClosingTimerTimeout
        End Sub
    End Class
    ' << raddocking-features-flyoutbehavior-example_2_custom_flyout_behavior-vb
End Namespace
