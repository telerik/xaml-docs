Imports System
Imports System.Linq
Imports System.Windows
Imports System.Windows.Data
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class HowtoGetResourceFromClickedSlot
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



    End Class
    ' >> radscheduleview-howto-get-resource-from-clicked-slot-block_3-vb
    Public Class ClickedElementToResourceNameConverter
        Implements IValueConverter
        Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
            If TypeOf value Is Appointment Then
                Dim appointment = TryCast(value, Appointment)

                Return "The Resource for this Appointment is: " & appointment.Resources.First().ToString()
            ElseIf TypeOf value Is Slot Then
                Dim slot = TryCast(value, Slot)

                Return "The Resource for this Slot is: " & slot.Resources.First().ToString()
            End If

            Return Nothing
        End Function

        Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
            Return value
        End Function
    End Class
    ' << radscheduleview-howto-get-resource-from-clicked-slot-block_3-vb
End Namespace
