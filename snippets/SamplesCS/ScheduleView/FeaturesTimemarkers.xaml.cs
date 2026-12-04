using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.ScheduleView;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesTimemarkers : Window
    {
        public FeaturesTimemarkers()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-features-timemarkers-block_2-cs
        public class MyViewModel : ViewModelBase
        {
            public ObservableCollection<Appointment> Appointments { get; set; }
            public ObservableCollection<TimeMarker> TimeMarkers { get; set; }

            public MyViewModel()
            {
                this.Appointments = new ObservableCollection<Appointment>();
                this.TimeMarkers = new ObservableCollection<TimeMarker>() {
                new TimeMarker("Busy", new SolidColorBrush( Colors.Red ) ),
                new TimeMarker("Free", new SolidColorBrush( Colors.Green ) )
            };
            }
        }
        // << radscheduleview-features-timemarkers-block_2-cs

        private void SetDataContext()
        {
            // >> radscheduleview-features-timemarkers-block_4-cs
            this.DataContext = new MyViewModel();
            // << radscheduleview-features-timemarkers-block_4-cs
        }

    }
}