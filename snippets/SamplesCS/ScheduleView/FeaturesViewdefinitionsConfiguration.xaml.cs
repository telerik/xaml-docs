using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.ScheduleView;
using System.Windows.Controls;
using System;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class FeaturesViewdefinitionsConfiguration : Window
    {
        public FeaturesViewdefinitionsConfiguration()
        {
            this.InitializeComponent();
        }

        private DayViewDefinition dayDefintion = new DayViewDefinition();
        private WeekViewDefinition weekDefinition = new WeekViewDefinition();
        private MonthViewDefinition monthDefinition = new MonthViewDefinition();
        private MonthViewDefinition monthDefintion = new MonthViewDefinition();
        private TimelineViewDefinition timelineDefinition = new TimelineViewDefinition();

        private void ConfigureViewDefinitions()
        {
            // >> radscheduleview-features-viewdefinitions-configuration-block_2-cs
            dayDefintion.LargeChangeInterval = new Telerik.Windows.Controls.ScheduleView.
            DateTimeInterval(2, 0);
            monthDefinition.LargeChangeInterval = new Telerik.Windows.Controls.ScheduleView.
            DateTimeInterval(4, 2);
            // << radscheduleview-features-viewdefinitions-configuration-block_2-cs

            // >> radscheduleview-features-viewdefinitions-configuration-block_4-cs
            monthDefintion.SmallChangeInterval = new Telerik.Windows.Controls.ScheduleView.
            DateTimeInterval(11, 0);
            timelineDefinition.SmallChangeInterval = new Telerik.Windows.Controls.ScheduleView.
            DateTimeInterval(3, 0);
            // << radscheduleview-features-viewdefinitions-configuration-block_4-cs

            // >> radscheduleview-features-viewdefinitions-configuration-block_6-cs
            dayDefintion.DayStartTime = new TimeSpan(7, 30, 00);
            weekDefinition.DayStartTime = new TimeSpan(8, 0, 0);
            timelineDefinition.DayStartTime = new TimeSpan(11, 30, 0);
            // << radscheduleview-features-viewdefinitions-configuration-block_6-cs

            // >> radscheduleview-features-viewdefinitions-configuration-block_8-cs
            dayDefintion.DayEndTime = new TimeSpan(17, 30, 00);
            weekDefinition.DayEndTime = new TimeSpan(18, 0, 0);
            timelineDefinition.DayEndTime = new TimeSpan(21, 30, 0);
            // << radscheduleview-features-viewdefinitions-configuration-block_8-cs

            // >> radscheduleview-features-viewdefinitions-configuration-block_10-cs
            dayDefintion.VisibleDays = 4;
            weekDefinition.VisibleDays = 11;
            monthDefintion.VisibleDays = 21;
            timelineDefinition.VisibleDays = 9;
            // << radscheduleview-features-viewdefinitions-configuration-block_10-cs

            // >> radscheduleview-features-viewdefinitions-configuration-block_13-cs
            dayDefintion.Orientation = Orientation.Horizontal;
            weekDefinition.Orientation = Orientation.Horizontal;
            timelineDefinition.Orientation = Orientation.Vertical;
            // << radscheduleview-features-viewdefinitions-configuration-block_13-cs
        }

        // >> radscheduleview-features-viewdefinitions-configuration-block_14-cs
        public class MyViewModel : ExampleViewModel<Appointment>
        {
            private Func<object, bool> groupFilter;

            public MyViewModel()
            {
                this.groupFilter = new Func<object, bool>(this.GroupFilterFunc);
            }

            public Func<object, bool> GroupFilter
            {
                get
                {
                    return this.groupFilter;
                }
                private set
                {
                    if (this.groupFilter != value)
                    {
                        this.groupFilter = value;
                        this.OnPropertyChanged(() => this.GroupFilter);
                    }
                }
            }

            private bool GroupFilterFunc(object groupName)
            {
                if (groupName is DateTime)
                {
                    return ((DateTime)groupName).DayOfWeek == DayOfWeek.Saturday
                        || ((DateTime)groupName).DayOfWeek == DayOfWeek.Sunday;
                }
                return true;
            }
        }
        // << radscheduleview-features-viewdefinitions-configuration-block_14-cs

        class Wrapper31231
        {
            // >> radscheduleview-features-viewdefinitions-configuration-block_16-cs
            public class MyViewModel : ExampleViewModel<Appointment>
            {
                private Func<IGroupInfo, bool> subGroupsFilter;

                public MyViewModel()
                {
                    this.subGroupsFilter = new Func<IGroupInfo, bool>(this.FilterSpeakersByRooms);
                }

                public Func<IGroupInfo, bool> SubGroupsFilter
                {
                    get
                    {
                        return this.subGroupsFilter;
                    }
                    private set
                    {
                        this.subGroupsFilter = value;
                        this.OnPropertyChanged(() => this.SubGroupsFilter);
                    }
                }

                private bool FilterSpeakersByRooms(IGroupInfo groupInfo)
                {
                    if (groupInfo != null)
                    {
                        var currentResource = groupInfo.Name as Resource;

                        var parentResource = groupInfo.ParentGroupInfo.Name as Resource;

                        if (currentResource != null && parentResource != null)
                        {
                            // John Steel has only Expert level subjects.
                            if (currentResource.ResourceType == "Speaker")
                            {
                                if (currentResource.ResourceName == "John Steel" && parentResource.ResourceName != "Expert")
                                {
                                    return false;
                                }

                                // Howard Snyder has only Basic and Advanced level subjects.
                                if (currentResource.ResourceName == "Howard Snyder" && parentResource.ResourceName == "Expert")
                                {
                                    return false;
                                }

                                // Martine Rance has only Basic level subjects.
                                if (currentResource.ResourceName == "Martine Rance" && parentResource.ResourceName != "Basic")
                                {
                                    return false;
                                }

                                // Daniel Tonini has only Advanced level subjects.
                                if (currentResource.ResourceName == "Daniel Tonini" && parentResource.ResourceName != "Advanced")
                                {
                                    return false;
                                }
                            }
                        }

                        DateTime date;
                        // Hide the Advanced subgroup for the days that have no advanced subjects.
                        if (DateTime.TryParse(groupInfo.ParentGroupInfo.Name.ToString(), out date))
                        {
                            if (currentResource.ResourceName == "Basic" && (date.DayOfWeek >= DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Sunday))
                            {
                                return false;
                            }
                        }
                    }

                    return true;
                }
            }
            // << radscheduleview-features-viewdefinitions-configuration-block_16-cs
        }

        public class ExampleViewModel<T> : ViewModelBase
        {

        }
    }
}