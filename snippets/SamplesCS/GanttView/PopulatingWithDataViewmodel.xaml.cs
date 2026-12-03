using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Core;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class PopulatingWithDataViewmodel : Window
    {
        public PopulatingWithDataViewmodel()
        {
            this.InitializeComponent();
        }

        private class Scope2
        {
            // >> radganttview-populating-with-data-viewmodel-block_2-cs
            public class MyViewModel
            {
            }
            // << radganttview-populating-with-data-viewmodel-block_2-cs
        }

        // >> radganttview-populating-with-data-viewmodel-block_3-cs
        public class MyViewModel : PropertyChangedBase
        {
            private ObservableCollection<GanttTask> tasks;

            public ObservableCollection<GanttTask> Tasks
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
        }
        // << radganttview-populating-with-data-viewmodel-block_3-cs

        private class Scope4
        {
            public class MyViewModel
            {
                private ObservableCollection<GanttTask> tasks;

                // >> radganttview-populating-with-data-viewmodel-block_4-cs
                public MyViewModel()
                {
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
                }
                // << radganttview-populating-with-data-viewmodel-block_4-cs
            }
        }

        private void SetDataContext()
        {
            // >> radganttview-populating-with-data-viewmodel-block_6-cs
            this.DataContext = new MyViewModel();
            // << radganttview-populating-with-data-viewmodel-block_6-cs
        }
    }
}