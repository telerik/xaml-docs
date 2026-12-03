Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.TaskBoard

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class FeaturesIndicatorColor
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radtaskboard-features-indicator-color-block_1-vb
        Public Sub SetDataSource()
            Me.taskBoard.ItemsSource = GetTasks()
        End Sub

        Public Function GetTasks() As ObservableCollection(Of TaskBoardCardModel)
            Dim tasks As ObservableCollection(Of TaskBoardCardModel) = New ObservableCollection(Of TaskBoardCardModel) From {
                New TaskBoardCardModel() With {
        .Assignee = "Bella",
        .Title = "RadDocking: Create Unit Test ",
        .Description = "Add Unit Tests",
        .State = "Done",
        .CategoryName = "Low"
    },
                New TaskBoardCardModel() With {
        .Assignee = "Tomas",
        .Title = "RadPanelBar: IsExpanded property is not respected",
        .Description = "Fix Bug",
        .State = "Not Done",
        .CategoryName = "Medium"
    },
                New TaskBoardCardModel() With {
        .Assignee = "Smith",
        .Title = "RadChartView: Implement Animation Feature",
        .Description = "Implement animations for all series in RadChartView",
        .State = "In Progress",
        .CategoryName = "High"
    }
}

            Return tasks
        End Function
        ' << radtaskboard-features-indicator-color-block_1-vb

        Friend Class WrapperClass
            Private taskBoard As RadTaskBoard
            ' >> radtaskboard-features-indicator-color-block_3-vb
            Public Sub SetItemsSource()
                taskBoard.ItemsSource = GetTasks()
            End Sub

            Public Function GetTasks() As ObservableCollection(Of TaskBoardCardModel)
                Dim tasks As ObservableCollection(Of TaskBoardCardModel) = New ObservableCollection(Of TaskBoardCardModel) From {
                New TaskBoardCardModel() With {
        .Assignee = "Bella",
        .Title = "RadDocking: Create Unit Test ",
        .Description = "Add Unit Tests",
        .State = "Done",
        .CategoryName = "Low"
    },
                New TaskBoardCardModel() With {
        .Assignee = "Tomas",
        .Title = "RadPanelBar: IsExpanded property is not respected",
        .Description = "Fix Bug",
        .State = "Not Done",
        .CategoryName = "Medium",
        .ShowCategoryIndicator = False
    },
                New TaskBoardCardModel() With {
        .Assignee = "Smith",
        .Title = "RadChartView: Implement Animation Feature",
        .Description = "Implement animations for all series in RadChartView",
        .State = "In Progress",
        .CategoryName = "High"
    }
}

                Return tasks
            End Function
            ' << radtaskboard-features-indicator-color-block_3-vb
        End Class
    End Class
End Namespace
