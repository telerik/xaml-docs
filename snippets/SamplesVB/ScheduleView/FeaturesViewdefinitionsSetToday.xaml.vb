Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesViewdefinitionsSetToday
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private scheduleView As RadScheduleView = New RadScheduleView()

        Private Sub SetToday()
            ' >> radscheduleview-features-viewdefinitions-set-today-block_2-vb
            RadScheduleViewCommands.SetToday.Execute(Nothing, scheduleView)
            ' << radscheduleview-features-viewdefinitions-set-today-block_2-vb
        End Sub

    End Class
End Namespace
