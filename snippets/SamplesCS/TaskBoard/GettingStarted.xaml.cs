using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.TaskBoard;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radtaskboard-getting-started-block_1-cs
        public class MainViewModel
        {
            public ObservableCollection<TaskBoardCardModel> Data { get; set; }
            public MainViewModel()
            {
                Data = GetTasks();
            }
            public ObservableCollection<TaskBoardCardModel> GetTasks()
            {
                ObservableCollection<TaskBoardCardModel> tasks = new ObservableCollection<TaskBoardCardModel>
            {
                new TaskBoardCardModel() { Assignee = "Nancy Davolio", Description = "Task Description", State = "In Progress", Title = "Task Title" },

                new TaskBoardCardModel() { Assignee = "Andrew Fuller", Description = "Task Description", State = "Not Done", Title = "Task Title" },

                new TaskBoardCardModel() { Assignee = "Janet Leverling", Description = "Task Description", State = "Not Done", Title = "Task Title" },

                new TaskBoardCardModel() { Assignee = "Margaret Peacock", Description = "Task Description", State = "Not Done", Title = "Task Title" },

                new TaskBoardCardModel() { Assignee = "Steven Buchanan", Description = "Task Description", State = "Done", Title = "Task Title" },

                new TaskBoardCardModel() { Assignee = "Michael Suyama", Description = "Task Description", State = "Done", Title = "Task Title" },

                new TaskBoardCardModel() { Assignee = "Robert King", Description = "Task Description", State = "Done", Title = "Task Title" },

                new TaskBoardCardModel() { Assignee = "Laura Callahan", Description = "Task Description", State = "In Progress", Title = "Task Title" },

                new TaskBoardCardModel() { Assignee = "Anne Dodsworth", Description = "Task Description", State = "In Progress", Title = "Task Title" }
            };

                return tasks;
            }
        }
        // << radtaskboard-getting-started-block_1-cs

        // >> radtaskboard-getting-started-block_3-cs
        public void SetDataContext()
        {
            this.DataContext = new MainViewModel();
        }
        // << radtaskboard-getting-started-block_3-cs

    }
}