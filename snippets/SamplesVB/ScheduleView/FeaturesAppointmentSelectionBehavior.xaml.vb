Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesAppointmentSelectionBehavior
        Inherits Window
        Private scheduleView As RadScheduleView
        Public Sub New()
            Me.InitializeComponent()
            ' >> radscheduleview-features-appointment-selection-behavior-block_3-vb
            scheduleView.AppointmentSelectionBehavior = New AppointmentSelectionBehavior() With {
                .IsSynchronizedWithCurrentItem = False
            }
            ' << radscheduleview-features-appointment-selection-behavior-block_3-vb
        End Sub

        ' >> radscheduleview-features-appointment-selection-behavior-block_5-vb
        Public Class CustomAppointmentSelectionBehavior
            Inherits AppointmentSelectionBehavior
            Protected Overrides Function GetSelectedAppointments(state As AppointmentSelectionState, target As IOccurrence) As IEnumerable(Of IOccurrence)
                Dim result = MyBase.GetSelectedAppointments(state, target)

                If result.Skip(1).Any() Then
                    Dim firstSelected = state.CurrentSelectedAppointments.First()
                    Dim firstSelectedAppointment = GetAppointment(firstSelected)
                    Dim firstSelectedResource = firstSelectedAppointment.Resources(0)

                    Return result.Where(Function(occ) GetAppointment(occ).Resources.Contains(firstSelectedResource))
                End If
                Return result
            End Function

            Private Shared Function GetAppointment(occurence As IOccurrence) As IAppointment
                Return If(TypeOf occurence Is IAppointment, CType(occurence, IAppointment), CType(occurence, Occurrence).Appointment)
            End Function
        End Class
        ' << radscheduleview-features-appointment-selection-behavior-block_5-vb

    End Class
    ' >> radscheduleview-features-appointment-selection-behavior-block_4-vb
    Public Class CustomAppointmentSelectionBehavior
        Inherits AppointmentSelectionBehavior
    End Class
    ' << radscheduleview-features-appointment-selection-behavior-block_4-vb
End Namespace
