Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports System

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class HowtoSetCustomAppointmentHeight
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace WpfApplication.SamplesCS.ScheduleView.HowtoSetCustomAppointmentHeightNS
    ' >> radscheduleview-howto-set-custom-appointment-height-block_3-vb
    Public Class AppointmentStyleSelector
        Inherits OrientedAppointmentItemStyleSelector
        Public Property SmallAppointmentStyle As Style
        Public Property RegularAppointmentStyle As Style
        Public Property BigAppointmentStyle As Style

        Public Overrides Function SelectStyle(item As Object, container As DependencyObject, activeViewDefinition As ViewDefinitionBase) As Style
            Dim appointment = TryCast(item, Appointment)

            If appointment IsNot Nothing Then
                If appointment.Duration() <= New TimeSpan(1, 0, 0) Then
                    Return SmallAppointmentStyle
                ElseIf appointment.Duration() <= New TimeSpan(2, 0, 0) Then
                    Return RegularAppointmentStyle
                ElseIf appointment.Duration() > New TimeSpan(2, 0, 0) Then
                    Return BigAppointmentStyle
                End If
            End If

            Return MyBase.SelectStyle(item, container, activeViewDefinition)
        End Function
    End Class
    ' << radscheduleview-howto-set-custom-appointment-height-block_3-vb

End Namespace
