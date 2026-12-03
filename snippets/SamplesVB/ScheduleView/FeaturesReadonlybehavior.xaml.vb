Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesReadonlybehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class

    ' >> radscheduleview-features-readonlybehavior-block_2-vb
    Public Class CustomReadonlyBehavior
        Inherits ReadOnlyBehavior
        Public Overrides Function CanSaveAppointment(readOnlySettings As IReadOnlySettings, occurrence As IOccurrence) As Boolean
            Return MyBase.CanSaveAppointment(readOnlySettings, occurrence)
        End Function

        Public Overrides Function CanEditAppointment(readOnlySettings As IReadOnlySettings, occurrence As IOccurrence) As Boolean
            Return MyBase.CanEditAppointment(readOnlySettings, occurrence)
        End Function

        Public Overrides Function CanDragAppointment(readOnlySettings As IReadOnlySettings, occurrence As IOccurrence) As Boolean
            Return MyBase.CanDragAppointment(readOnlySettings, occurrence)
        End Function

        Public Overrides Function CanResizeAppointment(readOnlySettings As IReadOnlySettings, occurrence As IOccurrence) As Boolean
            Return MyBase.CanResizeAppointment(readOnlySettings, occurrence)
        End Function

        Public Overrides Function CanDeleteAppointment(readOnlySettings As IReadOnlySettings, occurrence As IOccurrence) As Boolean
            Return MyBase.CanDeleteAppointment(readOnlySettings, occurrence)
        End Function

        Public Overrides Function CanEditSlot(readOnlySettings As IReadOnlySettings, slot As Slot) As Boolean
            Return MyBase.CanEditSlot(readOnlySettings, slot)
        End Function
    End Class
    ' << radscheduleview-features-readonlybehavior-block_2-vb

End Namespace
