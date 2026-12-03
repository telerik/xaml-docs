Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.DateRangePicker
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private dateRangePicker As RadDateRangePicker = New RadDateRangePicker()

        Private Sub ShowDropDown()
            ' >> raddaterangepicker-getting-started-showing_the_drop_down_programmatically-vb
            dateRangePicker.IsDropDownOpen = True
            ' << raddaterangepicker-getting-started-showing_the_drop_down_programmatically-vb
        End Sub


    End Class
End Namespace
