Imports System.Collections
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView
Imports Telerik.Windows.DragDrop.Behaviors

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class BehaviorsListboxandscheduleview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> dragdropmanager-behaviors-listboxandscheduleview-block_1-vb
    Public Class ScheduleViewToAppointmentConverter
        Inherits DataConverter
        Public Overrides Function GetConvertToFormats() As String()
            Return New String() {GetType(ScheduleViewDragDropPayload).FullName}
        End Function

        Public Overrides Function ConvertTo(data As Object, format As String) As Object

            If Equals(format, GetType(ScheduleViewDragDropPayload).FullName) AndAlso DataObjectHelper.GetDataPresent(data, GetType(Appointment), False) Then
                Dim appointments = CType(DataObjectHelper.GetData(data, GetType(Appointment), False), IEnumerable)
                If appointments IsNot Nothing Then
                    Return New ScheduleViewDragDropPayload(Nothing, appointments.OfType(Of IOccurrence)().ToList())
                End If
            End If
            Return Nothing
        End Function
    End Class
    ' << dragdropmanager-behaviors-listboxandscheduleview-block_1-vb

    ' >> dragdropmanager-behaviors-listboxandscheduleview-block_2-vb
    Public Class CustomScheduleViewDragDropBehavior
        Inherits ScheduleViewDragDropBehavior
        Public Overrides Function ConvertDraggedData(data As Object) As IEnumerable(Of IOccurrence)
            If DataObjectHelper.GetDataPresent(data, GetType(Appointment), False) Then
                Dim appointments = TryCast(DataObjectHelper.GetData(data, GetType(Appointment), True), IEnumerable)
                If appointments IsNot Nothing Then
                    Return appointments.OfType(Of IOccurrence)()
                End If
            End If

            Return MyBase.ConvertDraggedData(data)
        End Function
    End Class
    ' << dragdropmanager-behaviors-listboxandscheduleview-block_2-vb
End Namespace
