using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Data;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.TaskBoard;
using Telerik.Documents.Spreadsheet.Expressions.Functions;
using Telerik.Windows.Persistence.Core;
using WpfApplication.SamplesCS.PanelBar;

namespace WpfApplication.SamplesCS.TaskBoard
{
    public partial class PopulatingWithDataDataBindingToCvs : Window
    {
        public PopulatingWithDataDataBindingToCvs()
        {
            this.InitializeComponent();
            // >> radtaskboard-populating-with-data-data-binding-to-cvs-block_2-xaml
            this.DataContext = new MainViewModel();
            // << radtaskboard-populating-with-data-data-binding-to-cvs-block_2-xaml
        }

        // >> radtaskboard-populating-with-data-data-binding-to-cvs-block_1-cs
        public class MainViewModel
        {
            public CollectionViewSource CollectionView { get; set; }

            public MainViewModel()
            {
                CollectionView = new CollectionViewSource() { Source = GetTasks() };
                CollectionView.GroupDescriptions.Add(new PropertyGroupDescription("State"));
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
                    IconPath = @"/Project_NameSpace;component/Images/Bella.jpg",
                    ShowCategoryIndicator = true,

                };
                task.Tags.Add("Important");
                task.Tags.Add(2);
                task.Tags.Add(DateTime.Now);
                tasks.Add(task);

                task = new TaskBoardCardModel()
                {
                    Assignee = "Tomas",
                    Title = "RadPanelBar: IsExpanded property is not respected",
                    Description = "Fix Bug",
                    State = "In Progress",
                    CategoryName = "Medium",
                    IconPath = @"/Project_NameSpace;component/Images/Tomas.jpg",
                    ShowCategoryIndicator = false,
                };
                task.Tags.Add("R1");
                tasks.Add(task);

                task = new TaskBoardCardModel()
                {
                    Assignee = "Peter",
                    Title = "RadChartView: Implement Animation Feature",
                    Description = "Implement animmations for all series in RadChartView.",
                    State = "Done",
                    CategoryName = "High",
                    IconPath = @"/Project_NameSpace;component/Images/Peter.jpg",
                    ShowCategoryIndicator = true,
                };
                task.Tags.Add("Complex");
                tasks.Add(task);

                return tasks;
            }
        }
        // << radtaskboard-populating-with-data-data-binding-to-cvs-block_1-cs

    }
}