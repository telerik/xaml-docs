Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Controls.Scheduling

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class GettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
    ' >> radganttview-getting-started-example_3_creating_a_viewmodel-vb
    Public Class ViewModel
        Inherits ViewModelBase
        Private visibleRangeField As DateRange

        Public Sub New()
            Dim [date] = Date.Now

            Dim task1 = New GanttTask([date], [date].AddDays(1), "task 1")
            Dim task2 = New GanttTask([date].AddDays(1), [date].AddDays(1).AddHours(15), "task 2")
            Dim mainTask = New GanttTask([date], [date].AddDays(2), "my task")
            mainTask.Children.Add(task1)
            mainTask.Children.Add(task2)

            Tasks = New ObservableCollection(Of GanttTask)() From {
                mainTask
            }

            VisibleRange = New DateRange([date].AddHours(-12), [date].AddDays(12))
        End Sub
        Public Property Tasks As ObservableCollection(Of GanttTask)

        Public Property VisibleRange As DateRange
            Get
                Return visibleRangeField
            End Get
            Set(value As DateRange)
                visibleRangeField = value
                OnPropertyChanged(Function() VisibleRange)
            End Set
        End Property
    End Class
    ' << radganttview-getting-started-example_3_creating_a_viewmodel-vb

End Namespace
