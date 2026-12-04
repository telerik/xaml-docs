Imports System.Windows
Imports Telerik.Windows.Controls.DateRangePicker

Namespace WpfApplication.SamplesCS.DateRangePicker
    Public Partial Class CustomRanges
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> raddaterangepicker-custom-ranges-adding_and_removing_ranges_in_the_customrangesloadingeventargs_event_handler-vb
        Private Sub RadDateRangePicker_CustomRangesLoading(sender As Object, e As CustomRangesLoadingEventArgs)
            ' removes the first predefined range
            e.CustomRanges.RemoveAt(0)

            ' adds a new custom range
            Dim newRange = New CustomRange("Last 42 days") With {
    .StartDate = Date.Today.AddDays(-42),
    .EndDate = Date.Today
}
            e.CustomRanges.Add(newRange)
        End Sub
        ' << raddaterangepicker-custom-ranges-adding_and_removing_ranges_in_the_customrangesloadingeventargs_event_handler-vb


    End Class
End Namespace
