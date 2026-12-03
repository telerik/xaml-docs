using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.TaskBoard;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class FeaturesIndicatorColor : Window
    {
        public FeaturesIndicatorColor()
        {
            this.InitializeComponent();
        }

        // >> radtaskboard-features-indicator-color-block_1-cs
        public void SetDataSource()
        {
            taskBoard.ItemsSource = GetTasks();
        }

        public ObservableCollection<TaskBoardCardModel> GetTasks()
        {
            ObservableCollection<TaskBoardCardModel> tasks = new ObservableCollection<TaskBoardCardModel>
        {
            new TaskBoardCardModel()
            {
                Assignee = "Bella",
                Title = "RadDocking: Create Unit Test ",
                Description = "Add Unit Tests",
                State = "Done",
                CategoryName = "Low"
            },

            new TaskBoardCardModel()
            {
                Assignee = "Tomas",
                Title = "RadPanelBar: IsExpanded property is not respected",
                Description = "Fix Bug",
                State = "Not Done",
                CategoryName = "Medium"
            },

            new TaskBoardCardModel()
            {
                Assignee = "Smith",
                Title = "RadChartView: Implement Animation Feature",
                Description = "Implement animations for all series in RadChartView",
                State = "In Progress",
                CategoryName = "High",
            }
        };

            return tasks;
        }
        // << radtaskboard-features-indicator-color-block_1-cs

        class WrapperClass
        {
            RadTaskBoard taskBoard;
            // >> radtaskboard-features-indicator-color-block_3-cs
            public void SetItemsSource()
            {
                taskBoard.ItemsSource = GetTasks();
            }

            public ObservableCollection<TaskBoardCardModel> GetTasks()
            {
                ObservableCollection<TaskBoardCardModel> tasks = new ObservableCollection<TaskBoardCardModel>
        {
            new TaskBoardCardModel()
            {
                Assignee = "Bella",
                Title = "RadDocking: Create Unit Test ",
                Description = "Add Unit Tests",
                State = "Done",
                CategoryName = "Low"
            },

            new TaskBoardCardModel()
            {
                Assignee = "Tomas",
                Title = "RadPanelBar: IsExpanded property is not respected",
                Description = "Fix Bug",
                State = "Not Done",
                CategoryName = "Medium",
                ShowCategoryIndicator = false
            },

            new TaskBoardCardModel()
            {
                Assignee = "Smith",
                Title = "RadChartView: Implement Animation Feature",
                Description = "Implement animations for all series in RadChartView",
                State = "In Progress",
                CategoryName = "High",
            }
        };

                return tasks;
            }
            // << radtaskboard-features-indicator-color-block_3-cs
        }
    }
}