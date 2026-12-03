Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.TaskBoard
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class PopulatingWithDataDataBindingToTaskboardcardmodel
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radtaskboard-populating-with-data-data-binding-to-taskboardcardmodel-block_1-vb
    Public Class MainViewModel
        Inherits ViewModelBase
        Public Property Data As ObservableCollection(Of TaskBoardCardModel)

        Public Sub New()
            Data = GetTasks()
        End Sub

        Public Function GetTasks() As ObservableCollection(Of TaskBoardCardModel)
            Dim tasks As ObservableCollection(Of TaskBoardCardModel) = New ObservableCollection(Of TaskBoardCardModel)()
            Dim task As TaskBoardCardModel = New TaskBoardCardModel() With {
    .Assignee = "Bella",
    .Title = "RadDocking: Unit Test",
    .Description = "Add Unit Tests",
    .State = "Not Done",
    .CategoryName = "Low",
    .IconPath = "/Project_NameSpace;component/Images/Bella.jpg"
}
            task.Tags.Add(New TagModel() With {
                .TagName = "Important",
                .TagColor = Brushes.Red
            })
            task.Tags.Add(New TagModel() With {
                .TagName = "2",
                .TagColor = Brushes.Yellow
            })
            task.Tags.Add(New TagModel() With {
                .TagName = Date.Now.ToShortDateString(),
                .TagColor = Brushes.Green
            })
            tasks.Add(task)

            task = New TaskBoardCardModel() With {
    .Assignee = "Tomas",
    .Title = "RadPanelBar: IsExpanded property is not respected",
    .Description = "Fix Bug",
    .State = "In Progress",
    .CategoryName = "Medium",
    .IconPath = "/Project_NameSpace;component/Images/Tomas.jpg"
}
            task.Tags.Add(New TagModel() With {
                .TagName = "R1",
                .TagColor = Brushes.Blue
            })
            tasks.Add(task)

            task = New TaskBoardCardModel() With {
    .Assignee = "Peter",
    .Title = "RadChartView: Implement Animation Feature",
    .Description = "Implement animmations for all series in RadChartView.",
    .State = "Done",
    .CategoryName = "High",
    .IconPath = "/Project_NameSpace;component/Images/Peter.jpg"
}
            task.Tags.Add(New TagModel() With {
                .TagName = "Complex",
                .TagColor = Brushes.Red
            })
            tasks.Add(task)

            Return tasks
        End Function
    End Class

    Public Class TagModel
        Public Property TagName As String
        Public Property TagColor As Brush
    End Class
    ' << radtaskboard-populating-with-data-data-binding-to-taskboardcardmodel-block_1-vb


End Namespace
