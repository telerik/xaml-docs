using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls.Scheduling;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class FeaturesItemsCustomGantttask : Window
    {
        public FeaturesItemsCustomGantttask()
        {
            this.InitializeComponent();
        }

        private class Scope1
        {
            // >> radganttview-features-items-custom-gantttask-block_1-cs
            public class MyGanttTask : GanttTask
            {
            }
            // << radganttview-features-items-custom-gantttask-block_1-cs
        }

        // >> radganttview-features-items-custom-gantttask-block_2-cs
        public class MyGanttTask : GanttTask
        {
            public string CustomDescription { get; set; }
        }
        // << radganttview-features-items-custom-gantttask-block_2-cs

        // >> radganttview-features-items-custom-gantttask-block_3-cs
        public class ViewModel : ViewModelBase
        {
            private ObservableCollection<MyGanttTask> tasks;

            private DateRange visibleTime;

            public ViewModel()
            {
                var date = DateTime.Now;
                var ganttAPI = new MyGanttTask()
                {
                    Start = date,
                    End = date.AddDays(2),
                    Title = "Design public API",
                    Description = "Description: Design public API",
                    CustomDescription = "Custom Description: Design public API"
                };
                var ganttRendering = new MyGanttTask()
                {
                    Start = date.AddDays(2).AddHours(8),
                    End = date.AddDays(4),
                    Title = "Gantt Rendering",
                    Description = "Description: Gantt Rendering",
                    CustomDescription = "Custom Description: Gantt Rendering"
                };
                var ganttDemos = new MyGanttTask()
                {
                    Start = date.AddDays(4.5),
                    End = date.AddDays(7),
                    Title = "Gantt Demos",
                    Description = "Description: Gantt Demos",
                    CustomDescription = "Custom Description: Gantt Demos"
                };
                var milestone = new MyGanttTask()
                {
                    Start = date.AddDays(7),
                    End = date.AddDays(7).AddHours(1),
                    Title = "Review",
                    Description = "Description: Review",
                    IsMilestone = true,
                    CustomDescription = "Custom Description: Review"
                };

                ganttRendering.Dependencies.Add(new Dependency() { FromTask = ganttAPI });
                ganttDemos.Dependencies.Add(new Dependency() { FromTask = ganttRendering });

                var iterationTask = new MyGanttTask()
                {
                    Start = date,
                    End = date.AddDays(7),
                    Title = "Iteration 1",
                    Children = { ganttAPI, ganttRendering, ganttDemos, milestone },
                    CustomDescription = "Custom Description: Iteration 1"
                };

                this.tasks = new ObservableCollection<MyGanttTask>() { iterationTask };
                this.visibleTime = new DateRange(date.AddDays(-1), date.AddDays(9));
            }

            public ObservableCollection<MyGanttTask> Tasks
            {
                get
                {
                    return tasks;
                }
                set
                {
                    tasks = value;
                    OnPropertyChanged(() => Tasks);
                }
            }

            public DateRange VisibleTime
            {
                get { return this.visibleTime; }
                set
                {
                    if (this.visibleTime != value)
                    {
                        this.visibleTime = value;
                        this.OnPropertyChanged(() => this.VisibleTime);
                    }
                }
            }
        }
        // << radganttview-features-items-custom-gantttask-block_3-cs

        public class DependantExample : IDependant
        {
            private ObservableCollection<IDependency> Dependencies = new ObservableCollection<IDependency>();

            // >> radganttview-features-items-custom-gantttask-block_5-cs
            IEnumerable IDependant.Dependencies
            {
                get { return this.Dependencies; }
            }

            public IDependency AddDependency(IGanttTask fromTask, DependencyType type)
            {
                if (fromTask != null)
                {
                    var dependency = new Dependency { FromTask = fromTask, Type = type };

                    this.Dependencies.Add(dependency);
                    return dependency;
                }

                return null;
            }

            public bool RemoveDependency(IDependency dependency)
            {
                return false;
            }
            // << radganttview-features-items-custom-gantttask-block_5-cs
        }
    }
}