Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Core
Imports Telerik.Windows.Controls.GanttView
Imports Telerik.Windows.Controls.Scheduling

Namespace WpfApplication.SamplesCS.GanttView
    Public Partial Class FeaturesItemsExpandCollapse
        Inherits Window
        Private GanttView As RadGanttView
        Private ganttViewField As RadGanttView
        Private myTasksSource As IList(Of GanttTask)

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Class Scope1
            ' >> radganttview-features-items-expand-collapse-block_1-vb
            Public Class CustomInitialExpandBehavior
                Implements IInitialExpandBehavior
                '...
                ' << radganttview-features-items-expand-collapse-block_1-vb
                Public Function ShouldExpandItemByDefault(item As HierarchicalItem) As Boolean Implements IInitialExpandBehavior.ShouldExpandItemByDefault
                    Return False
                End Function
            End Class
        End Class

        ' >> radganttview-features-items-expand-collapse-block_2-vb
        Public Class CustomInitialExpandBehavior
            Implements IInitialExpandBehavior
            Public Function ShouldExpandItemByDefault(item As HierarchicalItem) As Boolean Implements IInitialExpandBehavior.ShouldExpandItemByDefault
                Dim shouldExpand = item.Level > 0

                Return shouldExpand
            End Function
        End Class
        ' << radganttview-features-items-expand-collapse-block_2-vb

        ' >> radganttview-features-items-expand-collapse-block_6-vb
        Private Sub ExpandButton_Click(sender As Object, e As RoutedEventArgs)
            Dim firstTask = TryCast(GanttView.TasksSource, IList(Of GanttTask))(0)
            GanttView.ExpandCollapseService.ExpandItem(firstTask)
        End Sub

        Private Sub CollapseButton_Click(sender As Object, e As RoutedEventArgs)
            Dim firstTask = TryCast(GanttView.TasksSource, IList(Of GanttTask))(0)
            GanttView.ExpandCollapseService.CollapseItem(firstTask)
        End Sub
        ' << radganttview-features-items-expand-collapse-block_6-vb

        Private Sub GetExpandedState()
            ' >> radganttview-features-items-expand-collapse-getting_the_expanded_state_of_gantttask_via_the_corresponding_hierarchicalitem-vb
            Dim task = myTasksSource(0)
            Dim hierarchicalItem = ganttViewField.ExpandCollapseService.HierarchicalCollectionAdapter.GetItemWrapperByItemKey(task)
            Dim isTaskExpanded = hierarchicalItem.IsExpanded
            ' << radganttview-features-items-expand-collapse-getting_the_expanded_state_of_gantttask_via_the_corresponding_hierarchicalitem-vb
        End Sub
    End Class
End Namespace
