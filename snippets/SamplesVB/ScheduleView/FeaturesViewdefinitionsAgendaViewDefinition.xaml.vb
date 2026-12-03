Imports System.Collections.ObjectModel
Imports System.Windows
Imports Telerik.Windows.Controls.ScheduleView

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesViewdefinitionsAgendaViewDefinition
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radscheduleview-features-viewdefinitions-agenda-view-definition-block_2-vb
            Dim currentDate = Date.Today
            Dim source = New ObservableCollection(Of Appointment)()
            For i = 0 To 4
                currentDate = Date.Today.AddDays(i)
                For k = 0 To 2
                    source.Add(New Appointment() With {
                        .Subject = "Appointment " & k.ToString(),
                        .Start = currentDate.AddHours(k),
                        .[End] = currentDate.AddHours(k + 1)
                    })
                Next
            Next

            Me.radScheduleView.AppointmentsSource = source
            ' << radscheduleview-features-viewdefinitions-agenda-view-definition-block_2-vb
        End Sub



    End Class
End Namespace
