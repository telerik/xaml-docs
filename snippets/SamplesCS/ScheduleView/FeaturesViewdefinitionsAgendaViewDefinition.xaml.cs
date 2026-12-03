using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesViewdefinitionsAgendaViewDefinition : Window
    {
        public FeaturesViewdefinitionsAgendaViewDefinition()
        {
            this.InitializeComponent();
            // >> radscheduleview-features-viewdefinitions-agenda-view-definition-block_2-cs
            var currentDate = DateTime.Today;
            var source = new ObservableCollection<Appointment>();
            for (int i = 0; i < 5; i++)
            {
                currentDate = DateTime.Today.AddDays(i);
                for (int k = 0; k < 3; k++)
                {
                    source.Add(new Appointment() { Subject = "Appointment " + k, Start = currentDate.AddHours(k), End = currentDate.AddHours(k + 1) });
                }
            }

            this.radScheduleView.AppointmentsSource = source;
            // << radscheduleview-features-viewdefinitions-agenda-view-definition-block_2-cs
        }



    }
}