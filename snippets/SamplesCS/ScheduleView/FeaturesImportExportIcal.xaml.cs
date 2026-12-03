using System.IO;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;
using Telerik.Windows.Controls.ScheduleView.ICalendar;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesImportExportIcal : Window
    {
        RadScheduleView scheduleView;
        public FeaturesImportExportIcal()
        {
            this.InitializeComponent();
            // >> radscheduleview-features-import-export-ical-block_1-cs
            using (StreamReader reader = File.OpenText("myfile.ics"))
            {
                var importer = new AppointmentCalendarImporter();
                var appointments = importer.Import(reader);

                // "this.scheduleView" refers to the RadScheduleView instance that you are targeting
                this.scheduleView.AppointmentsSource = appointments;
            }
            // << radscheduleview-features-import-export-ical-block_1-cs

            // >> radscheduleview-features-import-export-ical-block_3-cs
            using (StreamWriter writer = File.CreateText("myfile.ics"))
            {
                var exporter = new AppointmentCalendarExporter();

                // "this.scheduleView" refers to the RadScheduleView instance that you are targeting
                var apps = this.scheduleView.AppointmentsSource.OfType<Appointment>();
                exporter.Export(apps, writer);
            }
            // << radscheduleview-features-import-export-ical-block_3-cs

        }


    }
}