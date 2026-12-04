Imports System.Collections
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView
Imports Telerik.Windows.DragDrop.Behaviors

Namespace WpfApplication.SamplesCS.DragDropManagerCode
    Public Partial Class BehaviorsListboxdragdropbehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



    End Class
    Public Class MyItemClass
    End Class
    ' >> dragdropmanager-behaviors-listboxdragdropbehavior-creating_custom_drag_drop_behavior_that_allows_copy_items_in_the_same_listbox_instance-vb
    Public Class CustomListBoxDragDropBehavior
        Inherits ListBoxDragDropBehavior
        Protected Overrides Function CopyDraggedItems(state As Telerik.Windows.DragDrop.Behaviors.DragDropState) As IEnumerable(Of Object)
            Dim copiedItems = New List(Of Object)()
            For Each item In state.DraggedItems
                Dim copy = CreateItemCopy(item)
                copiedItems.Add(copy)
            Next
            Return copiedItems
        End Function

        Private Function CreateItemCopy(originaItem As Object) As Object
            Return originaItem ' create and return a copy of the item

        End Function
    End Class
    ' << dragdropmanager-behaviors-listboxdragdropbehavior-creating_custom_drag_drop_behavior_that_allows_copy_items_in_the_same_listbox_instance-vb
    ' >> dragdropmanager-behaviors-listboxdragdropbehavior-creating_the_dataconverter_class-vb
    Public Class CustomerToAppointmentConverter
        Inherits DataConverter
        Public Overrides Function GetConvertToFormats() As String()
            Return New String() {GetType(Appointment).FullName, GetType(Customer).FullName}
        End Function

        Public Overrides Function ConvertTo(data As Object, format As String) As Object
            Dim customers = CType(DataObjectHelper.GetData(data, GetType(Customer), False), IEnumerable)
            If customers IsNot Nothing AndAlso Equals(format, GetType(Appointment).FullName) Then
                Return customers.OfType(Of Customer)().[Select](Function(c) New Appointment With {
                    .Subject = c.Name
                })
            End If
            Dim appointments = CType(DataObjectHelper.GetData(data, GetType(Appointment), False), IEnumerable)
            If appointments IsNot Nothing AndAlso Equals(format, GetType(Customer).FullName) Then
                Return appointments.OfType(Of Appointment)().[Select](Function(a) New Customer With {
                    .Name = a.Subject
                })
            End If
            Return Nothing
        End Function
    End Class
    ' << dragdropmanager-behaviors-listboxdragdropbehavior-creating_the_dataconverter_class-vb
    Public Class Customer
        Public Property Name As String
    End Class
End Namespace
