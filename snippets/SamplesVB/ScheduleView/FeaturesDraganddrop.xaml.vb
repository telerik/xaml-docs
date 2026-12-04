Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.ScheduleView
Imports System.Linq
Imports System.Windows.Media
Imports System
Imports System.Collections
Imports System.Windows.Input

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesDraganddrop
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    Friend Class CustomDragDropBehavior
        Inherits ScheduleViewDragDropBehavior



        ' >> radscheduleview-features-draganddrop-block_1-vb
        Public Overrides Function CanDrop(state As DragDropState) As Boolean
            If state.IsControlPressed Then
                Return False
            End If

            Return MyBase.CanDrop(state)
        End Function
        ' << radscheduleview-features-draganddrop-block_1-vb

        ' >> radscheduleview-features-draganddrop-block_2-vb
        Public Overrides Function CanStartDrag(state As DragDropState) As Boolean
            If state.DraggedAppointments.Count() > 2 Then
                Return False
            End If

            Return MyBase.CanStartDrag(state)
        End Function
        ' << radscheduleview-features-draganddrop-block_2-vb

        ' >> radscheduleview-features-draganddrop-block_3-vb
        Public Overrides Sub Drop(state As DragDropState)
            Dim appointment = TryCast(state.Appointment, Appointment)

            If appointment.Category Is Nothing Then
                appointment.Category = New Category("Green Category", Brushes.Green)
            End If

            MyBase.Drop(state)
        End Sub
        ' << radscheduleview-features-draganddrop-block_3-vb

        ' >> radscheduleview-features-draganddrop-block_4-vb
        Public Overrides Function CanResize(state As DragDropState) As Boolean
            Dim destinationSlot = TryCast(state.DestinationSlots.First(), Slot)
            Dim duration = destinationSlot.End - destinationSlot.Start

            If duration <= New TimeSpan(0, 30, 0) OrElse duration > New TimeSpan(2, 0, 0) Then
                Return False
            End If

            Return MyBase.CanResize(state)
        End Function
        ' << radscheduleview-features-draganddrop-block_4-vb

        ' >> radscheduleview-features-draganddrop-block_5-vb
        Public Overrides Function CanStartResize(state As DragDropState) As Boolean
            Dim appointment = TryCast(state.Appointment, Appointment)

            If appointment.TimeMarker IsNot Nothing AndAlso appointment.TimeMarker.Equals(TimeMarker.Busy) Then
                Return False
            End If

            Return MyBase.CanStartResize(state)
        End Function
        ' << radscheduleview-features-draganddrop-block_5-vb

        ' >> radscheduleview-features-draganddrop-block_6-vb
        Public Overrides Sub Resize(state As DragDropState)
            Dim appointment = TryCast(state.Appointment, Appointment)
            Dim destinationSlot = TryCast(state.DestinationSlots.First(), Slot)
            Dim duration = destinationSlot.End - destinationSlot.Start
            appointment.Subject = "New duration: " & duration.ToString("h\:mm\:ss")
            MyBase.Resize(state)
        End Sub
        ' << radscheduleview-features-draganddrop-block_6-vb

        ' >> radscheduleview-features-draganddrop-block_7-vb
        Public Overrides Function ConvertDraggedData(data As Object) As IEnumerable(Of IOccurrence)
            If Telerik.Windows.DragDrop.Behaviors.DataObjectHelper.GetDataPresent(data, GetType(Meeting), False) Then
                Dim customers = TryCast(Telerik.Windows.DragDrop.Behaviors.DataObjectHelper.GetData(data, GetType(Customer), True), IEnumerable)
                If customers IsNot Nothing Then
                    Dim newApp = customers.OfType(Of Customer)().[Select](Function(c) New Appointment With {
                        .Subject = c.Name
                    })

                    Return newApp
                End If
            End If

            Return MyBase.ConvertDraggedData(data)
        End Function
        ' << radscheduleview-features-draganddrop-block_7-vb

        ' >> radscheduleview-features-draganddrop-block_8-vb
        Public Overrides Function CoerceDraggedItems(state As DragDropState) As IEnumerable(Of IOccurrence)
            Dim resource = TryCast(state.Appointment, Appointment).Resources.First()
            Dim allAppointments = state.SourceAppointmentsSource.Cast(Of IOccurrence)()
            Dim desiredAppointments = allAppointments.Where(Function(a) TryCast(a, Appointment).Resources.Any(Function(r) r Is resource))

            Return desiredAppointments
        End Function
        ' << radscheduleview-features-draganddrop-block_8-vb


    End Class
    Friend Class MyCustomClass2
        Inherits ScheduleViewDragDropBehavior
        ' >> radscheduleview-features-draganddrop-block_10-vb
        Public Overrides Function CanResize(state As DragDropState) As Boolean
            Dim destinationSlot = TryCast(state.DestinationSlots.First(), Slot)
            Dim duration = destinationSlot.End - destinationSlot.Start

            If duration <= New TimeSpan(0, 30, 0) OrElse duration >= New TimeSpan(2, 0, 1) Then
                ResizeCursor = Cursors.Wait
                Return False
            End If

            ResizeCursor = Cursors.SizeNS
            Return MyBase.CanResize(state)
        End Function
        ' << radscheduleview-features-draganddrop-block_10-vb
    End Class
    Friend Class Meeting

    End Class
    Friend Class Customer
        Private _Name As String

        Public Property Name As String
            Get
                Return _Name
            End Get
            Friend Set(value As String)
                _Name = value
            End Set
        End Property
    End Class
End Namespace
