Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.TransitionControl

Namespace WpfApplication.SamplesCS.TransitionControl
    Public Partial Class HowToRadtransitionNoInitialAnimation
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtransitioncontrol-how-to-radtransition-no-initial-animation-block_2-vb
        Private Sub RadTransitionControl_TransitionStatusChanged(sender As Object, e As TransitionStatusChangedEventArgs)
            If e.Status = TransitionStatus.Completed Then
                Me.TransitionControl.Duration = New TimeSpan(0, 0, 1)
            End If
        End Sub
        ' << radtransitioncontrol-how-to-radtransition-no-initial-animation-block_2-vb

    End Class
End Namespace
