using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class HowtoAddRadcomboboxToEditappointmentdialog : Window
    {
        public HowtoAddRadcomboboxToEditappointmentdialog()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-howto-add-radcombobox-to-editappointmentdialog-block_1-cs
        public class MainViewModel : ViewModelBase
        {
            public ObservableCollection<string> Locations { get; set; }
            public ObservableCollection<Appointment> Appointments { get; set; }

            public MainViewModel()
            {
                this.Appointments = new ObservableCollection<Appointment>();
                this.Locations = new ObservableCollection<string>() { "Sofia-301 Dobrudja", "Sofia-303 Trakia", "Sofia-304 Rose Fields", "Sofia-405 Iskar", "Sofia-605 Pirin" };
            }
        }
        // << radscheduleview-howto-add-radcombobox-to-editappointmentdialog-block_1-cs


        private void SetDataContext()
        {
            // >> radscheduleview-howto-add-radcombobox-to-editappointmentdialog-block_4-cs
            this.scheduleView1.DataContext = new MainViewModel();
            // << radscheduleview-howto-add-radcombobox-to-editappointmentdialog-block_4-cs
        }

    }
}