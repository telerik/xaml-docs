Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.TaskBoard

Namespace WpfApplication.SamplesCS.TaskBoard
    Public Partial Class FeaturesColumn
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radtaskboard-features-column-block_5-vb
            Me.taskBoard.Columns.Add(New TaskBoardColumn() With {
                .GroupName = "Not Done"
            })
            Me.taskBoard.Columns.Add(New TaskBoardColumn() With {
                .GroupName = "In Progress"
            })
            Me.taskBoard.Columns.Add(New TaskBoardColumn() With {
                .GroupName = "Done"
            })
            Me.taskBoard.ItemsSource = GetTasks()

            ' << radtaskboard-features-column-block_5-vb
        End Sub

        ' >> radtaskboard-features-column-block_1-vb
        Public Sub SetItemsSource()
            Me.taskBoard.ItemsSource = GetTasks()
        End Sub

        Public Function GetTasks() As ObservableCollection(Of TaskBoardCardModel)
            Dim tasks As ObservableCollection(Of TaskBoardCardModel) = New ObservableCollection(Of TaskBoardCardModel)()

            tasks.Add(New TaskBoardCardModel() With {
    .Assignee = "Bella",
    .Title = "RadDocking: Create Unit Test ",
    .Description = "Add Unit Tests",
    .State = "Not Done"
})

            tasks.Add(New TaskBoardCardModel() With {
    .Assignee = "Tomas",
    .Title = "RadPanelBar: Not IsExpanded property is not respected",
    .Description = "Fix Bug",
    .State = "In Progress"
})

            tasks.Add(New TaskBoardCardModel() With {
    .Assignee = "Smith",
    .Title = "RadChartView: Implement Animation Feature",
    .Description = "Implement animations for all series in RadChartView",
    .State = "Done"
})

            Return tasks
        End Function
        ' << radtaskboard-features-column-block_1-vb

        ' >> radtaskboard-features-column-block_3-vb
        Private Sub TaskBoard_AutoGeneratingColumn(sender As Object, e As TaskBoardAutoGeneratingColumnEventArgs)
            If Equals(e.Column.GroupName.ToString(), "Done") Then
                e.Cancel = True
            End If
        End Sub
        ' << radtaskboard-features-column-block_3-vb



    End Class
End Namespace
