using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls.Scheduling;
using Telerik.Windows.Controls.ScheduleView;
using Telerik.Windows.DragDrop.Behaviors;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesDragAndDropDragdropRadscheduleview : Window
    {
        public FeaturesDragAndDropDragdropRadscheduleview()
        {
            this.InitializeComponent();
        }

        private class Scope2
        {
            // >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_2-cs
            public class ViewModel : ViewModelBase
            {
                private ObservableCollection<Appointment> appointments;

                public ViewModel()
                {
                    this.appointments = this.GetAppointments();
                }

                public ObservableCollection<Appointment> Appointments
                {
                    get
                    {
                        return this.appointments;
                    }

                    set
                    {
                        this.appointments = value;
                        this.OnPropertyChanged(() => this.Appointments);
                    }
                }

                private ObservableCollection<Appointment> GetAppointments()
                {
                    var appointments = new ObservableCollection<Appointment>();
                    appointments.Add(new Appointment
                    {
                        Subject = "Alexander Tuckings",
                        Body = "Software Developer - C#, VB.NET / JavaScript",
                        Start = DateTime.Today,
                        End = DateTime.Today.AddHours(1)
                    });
                    appointments.Add(new Appointment
                    {
                        Subject = "Pett Grishith",
                        Body = "ASP.NET Support Officer - Microsot SQL Server 2005 /2008",
                        Start = DateTime.Today.AddDays(1),
                        End = DateTime.Today.AddDays(1).AddHours(2)
                    });
                    appointments.Add(new Appointment
                    {
                        Subject = "Earick Danstin",
                        Body = "Software Developer - experience with C# and ASP.NET, experience with MS SQL Server",
                        Start = DateTime.Today.AddDays(2),
                        End = DateTime.Today.AddDays(2).AddHours(3)
                    });

                    return appointments;
                }
            }
            // << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_2-cs
        }

        private class Scope4
        {
            // >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_4-cs
            public class ViewModel : ViewModelBase
            {
                //...
                private ObservableCollection<GanttTask> tasks;

                private DateRange visibleRange;

                public ViewModel()
                {
                    //...
                    var date = DateTime.Now;
                    var ganttAPI = new GanttTask() { Start = date, End = date.AddDays(2), Title = "Design public API" };
                    var ganttRendering = new GanttTask() { Start = date.AddDays(2).AddHours(8), End = date.AddDays(4), Title = "Gantt Rendering" };
                    var ganttDemos = new GanttTask() { Start = date.AddDays(5), End = date.AddDays(7), Title = "Gantt Demos" };
                    var milestone = new GanttTask() { Start = date.AddDays(7), End = date.AddDays(7).AddHours(1), Title = "Review", IsMilestone = true };
                    ganttRendering.Dependencies.Add(new Dependency() { FromTask = ganttAPI });
                    ganttDemos.Dependencies.Add(new Dependency() { FromTask = ganttRendering });
                    var iterationTask = new GanttTask(date, date.AddDays(7), "Iteration 1")
                    {
                        Children = { ganttAPI, ganttRendering, ganttDemos, milestone }
                    };
                    this.tasks = new ObservableCollection<GanttTask>() { iterationTask };
                    var start = this.tasks.Min(t => t.Start).Date;
                    var end = this.tasks.Max(t => t.End).Date;
                    this.visibleRange = new DateRange(start.AddHours(-12), end.AddDays(3));
                }

                public ObservableCollection<GanttTask> GanttTasks
                {
                    get
                    {
                        return this.tasks;
                    }

                    set
                    {
                        this.tasks = value;
                        this.OnPropertyChanged(() => this.GanttTasks);
                    }
                }

                public DateRange VisibleRange
                {
                    get
                    {
                        return this.visibleRange;
                    }

                    set
                    {
                        this.visibleRange = value;
                        this.OnPropertyChanged(() => this.VisibleRange);
                    }
                }
                //...
            }
            // << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_4-cs
        }
    }

    // >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_5-cs
    public class CustomGanttDragDropBehavior : GanttDragDropBehavior
    {
        protected override bool CanStartDrag(SchedulingDragDropState state)
        {
            return state.IsReorderOperation;
        }
    }
    // << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_5-cs

    // >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_6-cs
    public class CustomScheduleViewDragDropBehavior : ScheduleViewDragDropBehavior
    {
        public override IEnumerable<IOccurrence> ConvertDraggedData(object data)
        {
            var payload = DataObjectHelper.GetData(data, typeof(SchedulingDragOperationPayload), true) as SchedulingDragOperationPayload;
            if (payload != null)
            {
                return payload.DraggedItems.OfType<IGanttTask>().Select(p => new Appointment { Subject = p.Title, Start = p.Start, End = p.End }).ToList<IOccurrence>();
            }

            return base.ConvertDraggedData(data);
        }

        public override bool CanStartDrag(Telerik.Windows.Controls.DragDropState state)
        {
            return state.DraggedAppointments.Count() < 2;
        }
    }
    // << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_6-cs

    // >> radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_7-cs
    public class CustomScheduleViewConverter : IDataObjectProvider
    {
        public object GetData(string type, bool autoConvert, IEnumerable<IOccurrence> draggedAppointments)
        {
            if (type == typeof(IDateRange).FullName)
            {
                return draggedAppointments.Select(this.CreateGanttTaskForOccurence);
            }

            return null;
        }

        public string[] GetFormats()
        {
            return new[] { typeof(ScheduleViewDragDropPayload).FullName };
        }

        private IDateRange CreateGanttTaskForOccurence(IOccurrence arg)
        {
            var app = arg as IAppointment;
            if (app != null)
            {
                return new GanttTask { Title = app.Subject, Start = app.Start, End = app.End };
            }

            return null;
        }
    }
    // << radganttview-features-drag-and-drop-dragdrop-radscheduleview-block_7-cs
}