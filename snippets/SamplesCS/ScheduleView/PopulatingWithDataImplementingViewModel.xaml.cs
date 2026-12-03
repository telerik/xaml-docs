using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.ScheduleView;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class PopulatingWithDataImplementingViewModel : Window
    {
        public PopulatingWithDataImplementingViewModel()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-populating-with-data-implementing-view-model-block_2-cs
        public class MyViewModel
        {
        }
        // << radscheduleview-populating-with-data-implementing-view-model-block_2-cs

        // >> radscheduleview-populating-with-data-implementing-view-model-block_4-cs
        private ObservableCollection<Appointment> appointments;
        private ObservableCollection<ResourceType> resourceTypes;
        public ObservableCollection<Appointment> Appointments
        {
            get
            {
                return this.appointments;
            }
            set
            {
                this.appointments = value;
            }
        }
        public ObservableCollection<ResourceType> ResourcesTypes
        {
            get
            {
                return this.resourceTypes;
            }
            set
            {
                this.resourceTypes = value;
            }
        }
        // << radscheduleview-populating-with-data-implementing-view-model-block_4-cs

        // >> radscheduleview-populating-with-data-implementing-view-model-block_6-cs
        private ObservableCollection<ResourceType> GenerateResourceTypes()
        {
            ObservableCollection<ResourceType> result = new ObservableCollection<ResourceType>();

            ResourceType roomType = new ResourceType("Room");
            Resource room102 = new Resource("Room 102");
            Resource room203 = new Resource("Room 203");
            Resource room406 = new Resource("Room 406");
            roomType.Resources.Add(room102);
            roomType.Resources.Add(room203);
            roomType.Resources.Add(room406);

            ResourceType speakerType = new ResourceType("Speaker");
            Resource tomSpeaker = new Resource("Tom");
            Resource peterSpeaker = new Resource("Peter");
            speakerType.Resources.Add(tomSpeaker);
            speakerType.Resources.Add(peterSpeaker);

            result.Add(roomType);
            result.Add(speakerType);
            return result;
        }
        // << radscheduleview-populating-with-data-implementing-view-model-block_6-cs

        // >> radscheduleview-populating-with-data-implementing-view-model-block_8-cs
        public void SetData()
        {
            this.resourceTypes = this.GenerateResourceTypes();
            this.appointments = new ObservableCollection<Appointment>();
        }
        // << radscheduleview-populating-with-data-implementing-view-model-block_8-cs

        private void SetDataContext()
        {
            // >> radscheduleview-populating-with-data-implementing-view-model-block_11-cs
            this.DataContext = new MyViewModel();
            // << radscheduleview-populating-with-data-implementing-view-model-block_11-cs
        }

    }
}