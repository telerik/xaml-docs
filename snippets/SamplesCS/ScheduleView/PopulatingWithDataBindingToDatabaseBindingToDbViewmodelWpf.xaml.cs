using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Data.Entity;

namespace WpfApplication.SamplesCS.ScheduleView
{
    public partial class PopulatingWithDataBindingToDatabaseBindingToDbViewmodelWpf : Window
    {
        public PopulatingWithDataBindingToDatabaseBindingToDbViewmodelWpf()
        {
            this.InitializeComponent();
        }

        private List<SqlResourceType> ResourceTypes = new List<SqlResourceType>();
        private List<SqlTimeMarker> TimeMarkers = new List<SqlTimeMarker>();
        private List<SqlCategory> Categories = new List<SqlCategory>();

        // >> radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_2-cs
        private void OnSaveExecuted(object param)
        {
            ScheduleViewRepository.SaveData();
        }
        public static bool SaveData()
        {
            return ScheduleViewRepository.Context.SaveChanges() > 0;
        }
        // << radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_2-cs

        // >> radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_3-cs
        private void LoadData()
        {
            this.ResourceTypes.AddRange(ScheduleViewRepository.Context.SqlResourceTypes);

            this.TimeMarkers.AddRange(ScheduleViewRepository.Context.TimeMarkers);

            this.Categories.AddRange(ScheduleViewRepository.Context.Categories);
        }
        // << radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_3-cs

        // >> radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_4-cs
        private void OnAppointmentsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                var app = e.NewItems == null ? null : e.NewItems[0] as SqlAppointment;
                if (app != null && app.EntityState == EntityState.Added)
                {
                    ScheduleViewRepository.Context.AddToSqlAppointments(app);
                }
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                var app = e.OldItems == null ? null : e.OldItems[0] as SqlAppointment;
                if (app != null && ScheduleViewRepository.Context.SqlAppointments.Any(a => a.SqlAppointmentId == app.SqlAppointmentId))
                {
                    if (app.RecurrenceRule != null)
                    {
                        var tempList = app.RecurrenceRule.Exceptions.ToList();

                        foreach (SqlExceptionOccurrence item in tempList)
                        {
                            ScheduleViewRepository.Context.SqlExceptionOccurrences.DeleteObject(item);
                        }
                    }

                    var tempAppList = ScheduleViewRepository.Context.SqlAppointmentResources.ToList();

                    foreach (var item in tempAppList)
                    {
                        ScheduleViewRepository.Context.SqlAppointmentResources.DeleteObject(item);
                    }

                    ScheduleViewRepository.Context.SqlAppointments.DeleteObject(app);
                }
            }
        }
        // << radscheduleview-populating-with-data-binding-to-database-binding-to-db-viewmodel-wpf-block_4-cs

        public class ScheduleViewRepository
        {
            public static ScheduleViewDataContext Context { get; internal set; } = new ScheduleViewDataContext();

            public static bool SaveData()
            {
                return ScheduleViewRepository.Context.SaveChanges() > 0;
            }
        }

        public class ScheduleViewDataContext
        {
            public SqlEntitySet<SqlResourceType> SqlResourceTypes { get; set; } = new SqlEntitySet<SqlResourceType>();
            public SqlEntitySet<SqlTimeMarker> TimeMarkers { get; set; } = new SqlEntitySet<SqlTimeMarker>();
            public SqlEntitySet<SqlCategory> Categories { get; set; } = new SqlEntitySet<SqlCategory>();
            public SqlEntitySet<SqlAppointment> SqlAppointments { get; set; } = new SqlEntitySet<SqlAppointment>();
            public SqlEntitySet<SqlExceptionOccurrence> SqlExceptionOccurrences { get; set; } = new SqlEntitySet<SqlExceptionOccurrence>();
            public SqlEntitySet<SqlAppointmentResource> SqlAppointmentResources { get; set; } = new SqlEntitySet<SqlAppointmentResource>();

            public void AddToSqlAppointments(SqlAppointment appointment)
            {
                this.SqlAppointments.Add(appointment);
            }

            public int SaveChanges()
            {
                return 0;
            }
        }

        public class SqlEntitySet<T> : List<T>
        {
            public void DeleteObject(T item)
            {
                this.Remove(item);
            }
        }

        public class SqlResourceType
        {
        }

        public class SqlTimeMarker
        {
        }

        public class SqlCategory
        {
        }

        public class SqlAppointment
        {
            public int SqlAppointmentId { get; set; }
            public EntityState EntityState { get; set; }
            public SqlRecurrenceRule RecurrenceRule { get; set; }
        }

        public class SqlRecurrenceRule
        {
            public List<SqlExceptionOccurrence> Exceptions { get; set; } = new List<SqlExceptionOccurrence>();
        }

        public class SqlExceptionOccurrence
        {
        }

        public class SqlAppointmentResource
        {
        }
    }
}