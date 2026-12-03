Imports System.Windows
Imports Telerik.Windows.Controls.TransitionControl

Namespace WpfApplication.SamplesCS.TransitionControl
    Public Partial Class RadtransitionEventsOverview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtransitioncontrol-radtransition-events-overview-block_2-vb
        Private Sub RadTransitionControl_TriggeringTransition(sender As Object, e As TriggeringTransitionEventArgs)
            ' you can specify a condition for cancelling here
            e.Cancel = True
        End Sub
        ' << radtransitioncontrol-radtransition-events-overview-block_2-vb

        ' >> radtransitioncontrol-radtransition-events-overview-block_4-vb
        Private Sub RadTransitionControl_TransitionStatusChanged(sender As Object, e As TransitionStatusChangedEventArgs)
            Select Case e.Status
                                    ' The transition has been idle and a new transition is triggered.
                Case TransitionStatus.Started
                                    ' A new transition has started before the old one has completed.
                Case TransitionStatus.Interrupted
                                    ' The transition has completed and the RadTransitionControl is now idle.
                Case TransitionStatus.Completed
                Case Else
            End Select
        End Sub
        ' << radtransitioncontrol-radtransition-events-overview-block_4-vb

    End Class
End Namespace
