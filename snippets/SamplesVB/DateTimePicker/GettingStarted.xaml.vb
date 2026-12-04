Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateTimePicker
    Public Partial Class GettingStarted
        Inherits Window
        Private DateTimePicker As RadDateTimePicker

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub Example2And3Method()
            ' >> raddatetimepicker-getting-started-example_2_adding_raddatetimepicker_in_code_behind-vb
            Dim radDateTimePicker As RadDateTimePicker = New RadDateTimePicker()
            ' << raddatetimepicker-getting-started-example_2_adding_raddatetimepicker_in_code_behind-vb

            ' >> raddatetimepicker-getting-started-example_3_getting_the_selected_values-vb
            Dim userSelectedValue = radDateTimePicker.SelectedValue
            Dim userSelectedDate = radDateTimePicker.SelectedDate
            Dim userSelectedTime = radDateTimePicker.SelectedTime
            ' << raddatetimepicker-getting-started-example_3_getting_the_selected_values-vb
        End Sub

        Private Sub Example5Method()
            ' >> raddatetimepicker-getting-started-example_5_manually_updating_the_bound_property-vb
            DateTimePicker.DateTimeText = DateTimePicker.CurrentDateTimeText
            ' << raddatetimepicker-getting-started-example_5_manually_updating_the_bound_property-vb
        End Sub
    End Class
End Namespace
