using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.ScheduleView;
using System.Collections.Generic;
using System;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class PopulatingWithDataDataBindingSupportOverview : Window
    {
        public PopulatingWithDataDataBindingSupportOverview()
        {
            this.InitializeComponent();
        }

        // >> radscheduleview-populating-with-data-data-binding-support-overview-block_1-cs
        public class MyViewModel : ViewModelBase
        {
            private ObservableCollection<Appointment> appointments;
            public ObservableCollection<Appointment> Appointments
            {
                get
                {
                    if (this.appointments == null)
                    {
                        this.appointments = this.CreateAppointments();
                    }
                    return this.appointments;
                }
            }

            private ObservableCollection<Appointment> CreateAppointments()
            {
                var apps = new ObservableCollection<Appointment>();

                var app1 = new Appointment
                {
                    Subject = "Front-End Meeting",
                    Start = DateTime.Today.AddHours(9),
                    End = DateTime.Today.AddHours(10)
                };
                apps.Add(app1);

                var app2 = new Appointment
                {
                    Subject = "Planning Meeting",
                    Start = DateTime.Today.AddHours(11),
                    End = DateTime.Today.AddHours(12)
                };
                apps.Add(app2);

                return apps;
            }
        }
        // << radscheduleview-populating-with-data-data-binding-support-overview-block_1-cs

        // >> radscheduleview-populating-with-data-data-binding-support-overview-block_3-cs
        private ObservableCollection<ResourceType> resourceTypesSource;
        public ObservableCollection<ResourceType> ResourceTypesSource
        {
            get
            {
                if (this.resourceTypesSource == null)
                {
                    this.resourceTypesSource = new ObservableCollection<ResourceType>(this.CreateResources());
                }

                return this.resourceTypesSource;
            }
        }

        private List<ResourceType> CreateResources()
        {
            IEnumerable<IResource> resourcesProgrammes;
            IEnumerable<IResource> resourcesTVs;
            List<ResourceType> resourceTypes;

            resourcesProgrammes = new List<IResource>
            {
                new Resource("Movies", "Programme"),
                new Resource("Sports", "Programme"),
                new Resource("Shows", "Programme"),
                new Resource("Kids", "Programme"),
            };

            resourcesTVs = new List<IResource>
            {
                new Resource("LiveCastNews", "TV"),
                new Resource("Voozy", "TV"),
                new Resource("Sportix", "TV"),
            };
            resourceTypes = new List<ResourceType>();

            ResourceType resourceTypeProgramme = new ResourceType("Programme");
            resourceTypeProgramme.Resources.AddRange(resourcesProgrammes);
            ResourceType resourceTypeTV = new ResourceType("TV");
            resourceTypeTV.Resources.AddRange(resourcesTVs);

            resourceTypes.Add(resourceTypeProgramme);
            resourceTypes.Add(resourceTypeTV);

            return resourceTypes;
        }
        // << radscheduleview-populating-with-data-data-binding-support-overview-block_3-cs

        // >> radscheduleview-populating-with-data-data-binding-support-overview-block_5-cs
        private ObservableCollection<Category> categories;
        public ObservableCollection<Category> Categories
        {
            get
            {
                if (this.categories == null)
                {
                    this.categories = this.CreateCategories();
                }

                return this.categories;
            }
        }

        private ObservableCollection<Category> CreateCategories()
        {
            ObservableCollection<Category> categories = new ObservableCollection<Category>() {
                new Category( "Red Category", new SolidColorBrush( Colors.Red ) ),
                new Category( "Orange Category", new SolidColorBrush( Colors.Orange ) ),
                new Category( "Green Category", new SolidColorBrush( Colors.Green ) )};

            return categories;
        }
        // << radscheduleview-populating-with-data-data-binding-support-overview-block_5-cs

        // >> radscheduleview-populating-with-data-data-binding-support-overview-block_7-cs
        private ObservableCollection<TimeMarker> timeMarkers;
        public ObservableCollection<TimeMarker> TimeMarkers
        {
            get
            {
                if (this.timeMarkers == null)
                {
                    this.timeMarkers = this.CreateTimeMarkers();
                }

                return this.timeMarkers;
            }
        }

        private ObservableCollection<TimeMarker> CreateTimeMarkers()
        {
            ObservableCollection<TimeMarker> timeMarkers = new ObservableCollection<TimeMarker>() {
            new TimeMarker("Busy", new SolidColorBrush( Colors.Red ) ),
            new TimeMarker("Free", new SolidColorBrush( Colors.Green ) )};

            return timeMarkers;
        }
        // << radscheduleview-populating-with-data-data-binding-support-overview-block_7-cs

        // >> radscheduleview-populating-with-data-data-binding-support-overview-block_9-cs
        private GroupDescriptionCollection groupDescriptions;
        public GroupDescriptionCollection GroupDescriptions
        {
            get
            {
                if (this.groupDescriptions == null)
                {
                    this.groupDescriptions = new GroupDescriptionCollection() { new DateGroupDescription() };
                    TimeZoneGroupDescription groupDescription = new TimeZoneGroupDescription();
                    this.groupDescriptions.Add(groupDescription);
                }
                return this.groupDescriptions;
            }
        }
        // << radscheduleview-populating-with-data-data-binding-support-overview-block_9-cs

    }
}