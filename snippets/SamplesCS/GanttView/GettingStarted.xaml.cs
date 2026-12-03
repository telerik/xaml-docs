using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.GanttView;
using Telerik.Windows.Controls.Scheduling;

namespace WpfApplication.SamplesCS.GanttView
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }
    }
    // >> radganttview-getting-started-example_3_creating_a_viewmodel-cs
    public class ViewModel : ViewModelBase
    {
        private DateRange visibleRange;

        public ViewModel()
        {
            var date = DateTime.Now;

            var task1 = new GanttTask(date, date.AddDays(1), "task 1");
            var task2 = new GanttTask(date.AddDays(1), date.AddDays(1).AddHours(15), "task 2");

            var mainTask = new GanttTask(date, date.AddDays(2), "my task")
            {
                Children = { task1, task2 }
            };

            this.Tasks = new ObservableCollection<GanttTask>() { mainTask };

            this.VisibleRange = new DateRange(date.AddHours(-12), date.AddDays(12));
        }
        public ObservableCollection<GanttTask> Tasks { get; set; }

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
    }
    // << radganttview-getting-started-example_3_creating_a_viewmodel-cs

}