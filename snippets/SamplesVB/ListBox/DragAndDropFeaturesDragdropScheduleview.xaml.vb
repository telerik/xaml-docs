Imports System.Windows
Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.Collections.ObjectModel
Imports System.Linq
Imports Telerik.Windows.Controls.ScheduleView
Imports Telerik.Windows.DragDrop.Behaviors

Namespace WpfApplication.SamplesCS.ListBox
    Public Partial Class DragAndDropFeaturesDragdropScheduleview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class ViewModel
            ' >> radlistbox-drag-and-drop-features-dragdrop-scheduleview-block_2-vb
            Private _CustomersSource As System.Collections.ObjectModel.ObservableCollection(Of WpfApplication.SamplesCS.ListBox.Customer), _AppointmentsSource As System.Collections.ObjectModel.ObservableCollection(Of Telerik.Windows.Controls.ScheduleView.Appointment)

            Public Property CustomersSource As ObservableCollection(Of Customer)
                Get
                    Return _CustomersSource
                End Get
                Private Set(value As ObservableCollection(Of Customer))
                    _CustomersSource = value
                End Set
            End Property

            Public Property AppointmentsSource As ObservableCollection(Of Appointment)
                Get
                    Return _AppointmentsSource
                End Get
                Private Set(value As ObservableCollection(Of Appointment))
                    _AppointmentsSource = value
                End Set
            End Property
            Public Sub New()
                Dim monday = New DateTime(Date.Today.Year, Date.Today.Month, CalendarHelper.GetFirstDayOfWeek(Date.Today, DayOfWeek.Sunday).Day)
                CustomersSource = New ObservableCollection(Of Customer) From {
 New Customer With {
                   .ID = 1,
                   .Name = "Customer 1"
               },
 New Customer With {
                   .ID = 2,
                   .Name = "Customer 2"
               },
 New Customer With {
                   .ID = 3,
                   .Name = "Customer 3"
               },
 New Customer With {
                   .ID = 4,
                   .Name = "Customer 4"
               },
 New Customer With {
                   .ID = 5,
                   .Name = "Customer 5"
               }
}
                AppointmentsSource = New ObservableCollection(Of Appointment) From {
 New Appointment With {
                   .Start = monday,
                   .[End] = monday.AddHours(1),
                   .Subject = "Appointment 1"
               },
 New Appointment With {
                   .Start = monday,
                   .[End] = monday.AddHours(1),
                   .Subject = "Appointment 2"
               },
 New Appointment With {
                   .Start = monday,
                   .[End] = monday.AddHours(1),
                   .Subject = "Appointment 3"
               },
 New Appointment With {
                   .Start = monday,
                   .[End] = monday.AddHours(1),
                   .Subject = "Appointment 4"
               },
 New Appointment With {
                   .Start = monday,
                   .[End] = monday.AddHours(1),
                   .Subject = "Appointment 5"
               }
}
            End Sub
            ' << radlistbox-drag-and-drop-features-dragdrop-scheduleview-block_2-vb
        End Class
    End Class

    ' >> radlistbox-drag-and-drop-features-dragdrop-scheduleview-block_1-vb
    Public Class Customer
        Public Property Name As String
        Public Property ID As Integer
    End Class
    ' << radlistbox-drag-and-drop-features-dragdrop-scheduleview-block_1-vb

    ' >> radlistbox-drag-and-drop-features-dragdrop-scheduleview-block_3-vb
    Public Class AppointmentToCustomerConverter
        Inherits DataConverter
        Public Overrides Function GetConvertToFormats() As String()
            Return New String() {GetType(ScheduleViewDragDropPayload).FullName, GetType(Customer).FullName}
        End Function
        Public Overrides Function ConvertTo(data As Object, format As String) As Object
            Dim payload = TryCast(DataObjectHelper.GetData(data, GetType(ScheduleViewDragDropPayload), False), ScheduleViewDragDropPayload)
            If payload IsNot Nothing Then
                Dim customers = payload.DraggedAppointments
                Return customers.OfType(Of Appointment)().[Select](Function(a) New Customer With {
                    .Name = a.Subject
                })
            End If
            Return Nothing
        End Function
    End Class
    ' << radlistbox-drag-and-drop-features-dragdrop-scheduleview-block_3-vb

    ' >> radlistbox-drag-and-drop-features-dragdrop-scheduleview-block_4-vb
    Public Class ScheduleViewDragDropBehavior
        Inherits Telerik.Windows.Controls.ScheduleViewDragDropBehavior
        Public Property customers As Object
        Public Overrides Function ConvertDraggedData(data As Object) As IEnumerable(Of IOccurrence)
            If DataObjectHelper.GetDataPresent(data, GetType(Customer), False) Then
                Dim customers = TryCast(DataObjectHelper.GetData(data, GetType(Customer), True), IEnumerable)
                If customers IsNot Nothing Then
                    Dim newApp = customers.OfType(Of Customer)().[Select](Function(c) New Appointment With {
                        .Subject = c.Name
                    })
                    Return newApp
                End If
            End If
            Return MyBase.ConvertDraggedData(data)
        End Function
    End Class
    ' << radlistbox-drag-and-drop-features-dragdrop-scheduleview-block_4-vb
End Namespace
