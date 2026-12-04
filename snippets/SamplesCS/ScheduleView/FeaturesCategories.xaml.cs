using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.ScheduleView;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesCategories : Window
    {
        public FeaturesCategories()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-features-categories-block_2-cs
        public class MyViewModel : ViewModelBase
        {
            public ObservableCollection<Appointment> Appointments { get; set; }
            public ObservableCollection<Category> Categories { get; set; }

            public MyViewModel()
            {
                this.Appointments = new ObservableCollection<Appointment>();
                this.Categories = new ObservableCollection<Category>() {
                new Category( "Red Category", new SolidColorBrush( Colors.Red ) ),
                new Category( "Orange Category", new SolidColorBrush( Colors.Orange ) ),
                new Category( "Green Category", new SolidColorBrush( Colors.Green ) )
            };
            }
        }
        // << radscheduleview-features-categories-block_2-cs

        private void SetDataContext()
        {
            // >> radscheduleview-features-categories-block_4-cs
            this.DataContext = new MyViewModel();
            // << radscheduleview-features-categories-block_4-cs
        }

    }
}