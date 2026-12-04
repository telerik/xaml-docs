Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.TaskBoard

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtaskboard-getting-started-block_1-vb
        Public Class MainViewModel
            Public Property Data As ObservableCollection(Of TaskBoardCardModel)
            Public Sub New()
                Data = GetTasks()
            End Sub
            Public Function GetTasks() As ObservableCollection(Of TaskBoardCardModel)
                Dim tasks As ObservableCollection(Of TaskBoardCardModel) = New ObservableCollection(Of TaskBoardCardModel) From {
    New TaskBoardCardModel() With {
            .Assignee = "Nancy Davolio",
            .Description = "Task Description",
            .State = "In Progress",
            .Title = "Task Title"
        },
    New TaskBoardCardModel() With {
            .Assignee = "Andrew Fuller",
            .Description = "Task Description",
            .State = "Not Done",
            .Title = "Task Title"
        },
    New TaskBoardCardModel() With {
            .Assignee = "Janet Leverling",
            .Description = "Task Description",
            .State = "Not Done",
            .Title = "Task Title"
        },
    New TaskBoardCardModel() With {
            .Assignee = "Margaret Peacock",
            .Description = "Task Description",
            .State = "Not Done",
            .Title = "Task Title"
        },
    New TaskBoardCardModel() With {
            .Assignee = "Steven Buchanan",
            .Description = "Task Description",
            .State = "Done",
            .Title = "Task Title"
        },
    New TaskBoardCardModel() With {
            .Assignee = "Michael Suyama",
            .Description = "Task Description",
            .State = "Done",
            .Title = "Task Title"
        },
    New TaskBoardCardModel() With {
            .Assignee = "Robert King",
            .Description = "Task Description",
            .State = "Done",
            .Title = "Task Title"
        },
    New TaskBoardCardModel() With {
            .Assignee = "Laura Callahan",
            .Description = "Task Description",
            .State = "In Progress",
            .Title = "Task Title"
        },
    New TaskBoardCardModel() With {
            .Assignee = "Anne Dodsworth",
            .Description = "Task Description",
            .State = "In Progress",
            .Title = "Task Title"
        }
}

                Return tasks
            End Function
        End Class
        ' << radtaskboard-getting-started-block_1-vb

        ' >> radtaskboard-getting-started-block_3-vb
        Public Sub SetDataContext()
            DataContext = New MainViewModel()
        End Sub
        ' << radtaskboard-getting-started-block_3-vb

    End Class
End Namespace
