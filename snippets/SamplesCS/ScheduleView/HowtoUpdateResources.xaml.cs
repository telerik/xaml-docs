using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class HowtoUpdateResources : Window
    {
        ResourceTypeCollection ResourceTypes;
        IResourceType locationResType;
        List<Resource> resources = new List<Resource>();

        public HowtoUpdateResources()
        {
            this.InitializeComponent();
            // >> radscheduleview-howto-update-resources-block_5-cs
            locationResType.Resources.Add(new Resource("Room4"));
            ResourceTypes.Remove(locationResType);
            ResourceTypes.Add(locationResType);
            // << radscheduleview-howto-update-resources-block_5-cs
        }

        // >> radscheduleview-howto-update-resources-block_3-cs
        public class ViewModel : ViewModelBase
        {
            private bool _showRoom1 = true;
            private bool _showRoom2 = false;
            private bool _showRoom3 = true;
            private Func<object, bool> groupFilter;

            public bool ShowRoom1
            {
                get
                {
                    return this._showRoom1;
                }
                set
                {
                    if (this._showRoom1 != value)
                    {
                        this._showRoom1 = value;
                        this.OnPropertyChanged(() => this.ShowRoom1);
                        this.UpdateGroupFilter();
                    }
                }
            }
            public bool ShowRoom2
            {
                get
                {
                    return this._showRoom2;
                }
                set
                {
                    if (this._showRoom2 != value)
                    {
                        this._showRoom2 = value;
                        this.OnPropertyChanged(() => this.ShowRoom2);
                        this.UpdateGroupFilter();
                    }
                }
            }
            public bool ShowRoom3
            {
                get
                {
                    return this._showRoom3;
                }
                set
                {
                    if (this._showRoom3 != value)
                    {
                        this._showRoom3 = value;
                        this.OnPropertyChanged(() => this.ShowRoom3);
                        this.UpdateGroupFilter();
                    }
                }
            }

            public Func<object, bool> GroupFilter
            {
                get
                {
                    return this.groupFilter;
                }
                private set
                {
                    this.groupFilter = value;
                    this.OnPropertyChanged(() => this.GroupFilter);
                }
            }
            private void UpdateGroupFilter()
            {
            }
        }
        // << radscheduleview-howto-update-resources-block_3-cs
        class WrapeerClassess2323
        {
            // >> radscheduleview-howto-update-resources-block_4-cs
            private bool GroupFilterFunc(object groupName)
            {
                IResource resource = groupName as IResource;
                return resource == null ? true : this.GetEnabledGroups().Contains(resource.ResourceName, StringComparer.OrdinalIgnoreCase);
            }

            private IEnumerable<string> GetEnabledGroups()
            {
                List<string> enabledGroups = new List<string>();

                if (this.ShowRoom1) enabledGroups.Add("Room1");
                if (this.ShowRoom2) enabledGroups.Add("Room2");
                if (this.ShowRoom3) enabledGroups.Add("Room3");

                return enabledGroups;
            }

            private void UpdateGroupFilter()
            {
                this.GroupFilter = new Func<object, bool>(this.GroupFilterFunc);
            }
            // << radscheduleview-howto-update-resources-block_4-cs

            public Func<object, bool> GroupFilter { get; set; }
            public bool ShowRoom1 { get; set; }
            public bool ShowRoom2 { get; set; }
            public bool ShowRoom3 { get; set; }
        }




    }
}