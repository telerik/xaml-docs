using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.TaskBoard;
using System;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class PopulatingWithDataDataBindingToTaskboardcardmodel : Window
    {
        public PopulatingWithDataDataBindingToTaskboardcardmodel()
        {
            this.InitializeComponent();
        }
    }
    // >> radtaskboard-populating-with-data-data-binding-to-taskboardcardmodel-block_1-cs
    public class MainViewModel : ViewModelBase
    {
        public ObservableCollection<TaskBoardCardModel> Data { get; set; }

        public MainViewModel()
        {
            Data = GetTasks();
        }

        public ObservableCollection<TaskBoardCardModel> GetTasks()
        {
            ObservableCollection<TaskBoardCardModel> tasks = new ObservableCollection<TaskBoardCardModel>();
            TaskBoardCardModel task = new TaskBoardCardModel()
            {
                Assignee = "Bella",
                Title = "RadDocking: Unit Test",
                Description = "Add Unit Tests",
                State = "Not Done",
                CategoryName = "Low",
                IconPath = @"/Project_NameSpace;component/Images/Bella.jpg"

            };
            task.Tags.Add(new TagModel() { TagName = "Important", TagColor = Brushes.Red });
            task.Tags.Add(new TagModel() { TagName = "2", TagColor = Brushes.Yellow });
            task.Tags.Add(new TagModel() { TagName = DateTime.Now.ToShortDateString(), TagColor = Brushes.Green });
            tasks.Add(task);

            task = new TaskBoardCardModel()
            {
                Assignee = "Tomas",
                Title = "RadPanelBar: IsExpanded property is not respected",
                Description = "Fix Bug",
                State = "In Progress",
                CategoryName = "Medium",
                IconPath = @"/Project_NameSpace;component/Images/Tomas.jpg"
            };
            task.Tags.Add(new TagModel() { TagName = "R1", TagColor = Brushes.Blue });
            tasks.Add(task);

            task = new TaskBoardCardModel()
            {
                Assignee = "Peter",
                Title = "RadChartView: Implement Animation Feature",
                Description = "Implement animmations for all series in RadChartView.",
                State = "Done",
                CategoryName = "High",
                IconPath = @"/Project_NameSpace;component/Images/Peter.jpg"
            };
            task.Tags.Add(new TagModel() { TagName = "Complex", TagColor = Brushes.Red });
            tasks.Add(task);

            return tasks;
        }
    }

    public class TagModel
    {
        public string TagName { get; set; }
        public Brush TagColor { get; set; }
    }
    // << radtaskboard-populating-with-data-data-binding-to-taskboardcardmodel-block_1-cs


}