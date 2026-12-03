Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Data
Imports Telerik.Windows.Controls.TaskBoard

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class PopulatingWithDataDataBindingToCvs
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtaskboard-populating-with-data-data-binding-to-cvs-block_2-xaml
            DataContext = New MainViewModel()
            ' << radtaskboard-populating-with-data-data-binding-to-cvs-block_2-xaml
        End Sub

        ' >> radtaskboard-populating-with-data-data-binding-to-cvs-block_1-vb
        Public Class MainViewModel
            Public Property CollectionView As CollectionViewSource

            Public Sub New()
                CollectionView = New CollectionViewSource() With {
                    .Source = GetTasks()
                }
                CollectionView.GroupDescriptions.Add(New PropertyGroupDescription("State"))
            End Sub

            Public Function GetTasks() As ObservableCollection(Of TaskBoardCardModel)
                Dim tasks As ObservableCollection(Of TaskBoardCardModel) = New ObservableCollection(Of TaskBoardCardModel)()
                Dim task As TaskBoardCardModel = New TaskBoardCardModel() With {
    .Assignee = "Bella",
    .Title = "RadDocking: Unit Test",
    .Description = "Add Unit Tests",
    .State = "Not Done",
    .CategoryName = "Low",
    .IconPath = "/Project_NameSpace;component/Images/Bella.jpg",
    .ShowCategoryIndicator = True
}
                task.Tags.Add("Important")
                task.Tags.Add(2)
                task.Tags.Add(Date.Now)
                tasks.Add(task)

                task = New TaskBoardCardModel() With {
    .Assignee = "Tomas",
    .Title = "RadPanelBar: IsExpanded property is not respected",
    .Description = "Fix Bug",
    .State = "In Progress",
    .CategoryName = "Medium",
    .IconPath = "/Project_NameSpace;component/Images/Tomas.jpg",
    .ShowCategoryIndicator = False
}
                task.Tags.Add("R1")
                tasks.Add(task)

                task = New TaskBoardCardModel() With {
    .Assignee = "Peter",
    .Title = "RadChartView: Implement Animation Feature",
    .Description = "Implement animmations for all series in RadChartView.",
    .State = "Done",
    .CategoryName = "High",
    .IconPath = "/Project_NameSpace;component/Images/Peter.jpg",
    .ShowCategoryIndicator = True
}
                task.Tags.Add("Complex")
                tasks.Add(task)

                Return tasks
            End Function
        End Class
        ' << radtaskboard-populating-with-data-data-binding-to-cvs-block_1-vb

    End Class
End Namespace
