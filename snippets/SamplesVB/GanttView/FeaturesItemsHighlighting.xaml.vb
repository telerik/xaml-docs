Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Core

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesItemsHighlighting
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radganttview-features-items-highlighting-block_1-vb
        Public Class MyViewModel
            Inherits PropertyChangedBase
            Private tasksField As ObservableCollection(Of GanttTask)

            '...
            Public Property Tasks As ObservableCollection(Of GanttTask)

            Private highlightedTasksField As ObservableCollection(Of GanttTask)

            Public Property HighlightedTasks As ObservableCollection(Of GanttTask)
                Get
                    Return highlightedTasksField
                End Get
                Set(value As ObservableCollection(Of GanttTask))
                    highlightedTasksField = value
                    OnPropertyChanged(Function() HighlightedTasks)
                End Set
            End Property
            '...
        End Class
        ' << radganttview-features-items-highlighting-block_1-vb

        Private Class Scope2
            Public Class MyViewModel
                Public Property Tasks As ObservableCollection(Of GanttTask)

                Public Property HighlightedTasks As ObservableCollection(Of GanttTask)

                ' >> radganttview-features-items-highlighting-block_2-vb
                Public Sub New()
                    '...
                    HighlightedTasks = New ObservableCollection(Of GanttTask)() From {
                        Tasks(0),
                        Tasks(2)
                    }
                End Sub
                ' << radganttview-features-items-highlighting-block_2-vb
            End Class
        End Class
    End Class
End Namespace
