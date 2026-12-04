Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class EventsGrouping
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-events-grouping-block_2-vb
            AddHandler Me.clubsGrid.Grouping, AddressOf Me.clubsGrid_Grouping
            AddHandler Me.clubsGrid.Grouped, AddressOf Me.clubsGrid_Grouped
            AddHandler Me.clubsGrid.GroupRowIsExpandedChanged, AddressOf Me.clubsGrid_GroupRowIsExpandedChanged
            AddHandler Me.clubsGrid.GroupRowIsExpandedChanging, AddressOf Me.clubsGrid_GroupRowIsExpandedChanging
            ' << radgridview-events-grouping-block_2-vb
        End Sub



        ' >> radgridview-events-grouping-block_3-vb
        Private Sub clubsGrid_Grouping(sender As Object, e As GridViewGroupingEventArgs)
            If e.Action = GroupingEventAction.Place AndAlso e.Index > 0 Then
                e.Cancel = True
            End If
        End Sub
        ' << radgridview-events-grouping-block_3-vb

        ' >> radgridview-events-grouping-block_4-vb
        Private Sub clubsGrid_Grouped(sender As Object, e As GridViewGroupedEventArgs)
            Dim column As GridViewDataColumn = TryCast(CType(e.GroupDescriptor, ColumnGroupDescriptor).Column, GridViewDataColumn)
            Call MessageBox.Show("The GridView was grouped by column: " & column.Header.ToString())
        End Sub
        ' << radgridview-events-grouping-block_4-vb

        ' >> radgridview-events-grouping-block_5-vb
        Private Sub clubsGrid_GroupRowIsExpandedChanging(sender As Object, e As GroupRowCancelEventArgs)
            e.Cancel = True
        End Sub
        ' << radgridview-events-grouping-block_5-vb

        ' >> radgridview-events-grouping-block_6-vb
        Private Sub clubsGrid_GroupRowIsExpandedChanged(sender As Object, e As GroupRowEventArgs)
            Dim expandedGroup As GridViewGroupRow = TryCast(e.Row, GridViewGroupRow)
            If expandedGroup.IsExpanded Then
                expandedGroup.Background = New SolidColorBrush(Colors.Red)
            Else
                expandedGroup.Background = New SolidColorBrush(Colors.Green)
            End If
        End Sub
        ' << radgridview-events-grouping-block_6-vb
    End Class
End Namespace
