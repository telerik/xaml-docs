using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.TaskBoard;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class FeaturesColumn : Window
    {
        public FeaturesColumn()
        {
            this.InitializeComponent();
            // >> radtaskboard-features-column-block_5-cs
            this.taskBoard.Columns.Add(new TaskBoardColumn() { GroupName = "Not Done" });
            this.taskBoard.Columns.Add(new TaskBoardColumn() { GroupName = "In Progress" });
            this.taskBoard.Columns.Add(new TaskBoardColumn() { GroupName = "Done" });
            this.taskBoard.ItemsSource = this.GetTasks();

            // << radtaskboard-features-column-block_5-cs
        }

        // >> radtaskboard-features-column-block_1-cs
        public void SetItemsSource()
        {
            this.taskBoard.ItemsSource = this.GetTasks();
        }

        public ObservableCollection<TaskBoardCardModel> GetTasks()
        {
            ObservableCollection<TaskBoardCardModel> tasks = new ObservableCollection<TaskBoardCardModel>();

            tasks.Add(new TaskBoardCardModel()
            {
                Assignee = "Bella",
                Title = "RadDocking: Create Unit Test ",
                Description = "Add Unit Tests",
                State = "Not Done",
            });

            tasks.Add(new TaskBoardCardModel()
            {
                Assignee = "Tomas",
                Title = "RadPanelBar: Not IsExpanded property is not respected",
                Description = "Fix Bug",
                State = "In Progress",
            });

            tasks.Add(new TaskBoardCardModel()
            {
                Assignee = "Smith",
                Title = "RadChartView: Implement Animation Feature",
                Description = "Implement animations for all series in RadChartView",
                State = "Done",
            });

            return tasks;
        }
        // << radtaskboard-features-column-block_1-cs

        // >> radtaskboard-features-column-block_3-cs
        private void TaskBoard_AutoGeneratingColumn(object sender, TaskBoardAutoGeneratingColumnEventArgs e)
        {
            if (e.Column.GroupName.ToString() == "Done")
            {
                e.Cancel = true;
            }
        }
        // << radtaskboard-features-column-block_3-cs



    }
}