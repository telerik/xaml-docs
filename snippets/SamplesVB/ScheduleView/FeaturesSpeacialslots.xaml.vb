Imports System
Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesSpeacialslots
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radscheduleview-features-speacialslots-block_6-vb
            Dim ReadOnlySlots = New ObservableCollection(Of Slot)()
            Dim readOnlyslot As Slot = New Slot() With {
    .Start = Date.MinValue,
    .[End] = Date.MaxValue,
    .IsReadOnly = True
}
            readOnlyslot.Resources.Add(New Resource("Team", "Calendar"))
            ReadOnlySlots.Add(readOnlyslot)
            ' << radscheduleview-features-speacialslots-block_6-vb
            ' >> radscheduleview-features-speacialslots-block_1-vb
            Dim NonWorkingHours = New ObservableCollection(Of Slot)()
            Dim start As Date = New DateTime(2010, 1, 1, 8, 0, 0)
            Dim [end] As Date = New DateTime(2010, 1, 1, 18, 0, 0)
            NonWorkingHours.Add(New Slot([end], start.AddDays(1)) With {
                                .RecurrencePattern = New RecurrencePattern(Nothing, RecurrenceDays.Monday Or RecurrenceDays.Tuesday Or RecurrenceDays.Wednesday Or RecurrenceDays.Thursday, RecurrenceFrequency.Weekly, 1, Nothing, Nothing)
})

            NonWorkingHours.Add(New Slot([end], start.AddDays(3)) With {
                    .RecurrencePattern = New RecurrencePattern(Nothing, RecurrenceDays.Friday, RecurrenceFrequency.Weekly, 1, Nothing, Nothing)
})
            ' << radscheduleview-features-speacialslots-block_1-vb
        End Sub

        ' >> radscheduleview-features-speacialslots-block_9-vb
        Private Sub scheduleView_ShowDialog(sender As Object, e As ShowDialogEventArgs)
            Dim appointmentDialog = TryCast(e.DialogViewModel, AppointmentDialogViewModel)
            If appointmentDialog IsNot Nothing AndAlso appointmentDialog.IsReadOnly Then
                e.Cancel = True
            End If
        End Sub
        ' << radscheduleview-features-speacialslots-block_9-vb

    End Class

    ' >> radscheduleview-features-speacialslots-block_2-vb
    Public Class SpecialHourSlotStyleSelector
        Inherits ScheduleViewStyleSelector
        Private nonworkingHourStyleField As Style
        Public Property NonworkingHourStyle As Style
            Get
                Return nonworkingHourStyleField
            End Get
            Set(value As Style)
                nonworkingHourStyleField = value
            End Set
        End Property
        Public Overrides Function SelectStyle(item As Object, container As DependencyObject, activeViewDefinition As ViewDefinitionBase) As Style
            Return NonworkingHourStyle
        End Function
    End Class
    ' << radscheduleview-features-speacialslots-block_2-vb


End Namespace
