Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsColumnGroups
        Inherits Window
        Private GridView As RadGridView

        Public Sub New()
            Me.InitializeComponent()

            Dim groupsToAdd = New List(Of GridViewColumnGroup)()
            Dim groupsToRemove = New List(Of GridViewColumnGroup)()

            ' >> radgridview-columns-column-groups-example_4_add_or_remove_multiple_column_groups_at_once-vb
            GridView.ColumnGroups.AddRange(groupsToAdd)

            GridView.ColumnGroups.RemoveRange(groupsToRemove)
            ' << radgridview-columns-column-groups-example_4_add_or_remove_multiple_column_groups_at_once-vb

            ' >> radgridview-columns-column-groups-example_5_suspend_and_resume_notifications-vb
            GridView.ColumnGroups.SuspendNotifications()
            For Each group In groupsToAdd
                GridView.ColumnGroups.Add(group)
            Next

            For Each group In groupsToRemove

                GridView.ColumnGroups.Remove(group)
            Next

            GridView.ColumnGroups.ResumeNotifications()
            ' << radgridview-columns-column-groups-example_5_suspend_and_resume_notifications-vb
        End Sub
    End Class
End Namespace
