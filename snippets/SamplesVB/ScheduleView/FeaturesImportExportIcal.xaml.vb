Imports System.IO
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ScheduleView
Imports Telerik.Windows.Controls.ScheduleView.ICalendar

Namespace WpfApplication.SamplesCS.ScheduleView
    Public Partial Class FeaturesImportExportIcal
        Inherits Window
        Private scheduleView As RadScheduleView
        Public Sub New()
            Me.InitializeComponent()
            ' >> radscheduleview-features-import-export-ical-block_2-vb
            Using reader = File.OpenText("myfile.ics")
                Dim importer = New AppointmentCalendarImporter()
                Dim appointments = importer.Import(reader)

                ' "this.scheduleView" refers to the RadScheduleView instance that you are targeting
                scheduleView.AppointmentsSource = appointments
            End Using
            ' << radscheduleview-features-import-export-ical-block_2-vb

            ' >> radscheduleview-features-import-export-ical-block_4-vb
            Using writer = File.CreateText("myfile.ics")
                Dim exporter = New AppointmentCalendarExporter()

                ' "this.scheduleView" refers to the RadScheduleView instance that you are targeting
                Dim apps = scheduleView.AppointmentsSource.OfType(Of Appointment)()
                exporter.Export(apps, writer)
            End Using
            ' << radscheduleview-features-import-export-ical-block_4-vb

        End Sub


    End Class
End Namespace
