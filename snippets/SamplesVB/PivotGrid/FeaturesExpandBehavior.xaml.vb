Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Windows.Controls

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesExpandBehavior
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-expand-behavior-block_2-vb
            Dim pivot As RadPivotGrid = New RadPivotGrid()
            pivot.RowGroupsExpandBehavior = New GroupsExpandBehavior() With {
                .Expanded = False,
                .UpToLevel = 2
            }
            pivot.ColumnGroupsExpandBehavior = New GroupsExpandBehavior() With {
                .Expanded = False
            }
            ' << radpivotgrid-features-expand-behavior-block_2-vb
        End Sub



        ' >> radpivotgrid-features-expand-behavior-block_3-vb
        Public Sub ExpandGroupsButton_Click(sender As Object, e As RoutedEventArgs)
            TryCast(Me.pivot.RowGroupsExpandBehavior, GroupsExpandBehavior).Expanded = True
            TryCast(Me.pivot.ColumnGroupsExpandBehavior, GroupsExpandBehavior).Expanded = True
            Me.pivot.DataProvider.Refresh()
        End Sub

        Private Sub CollapseGroupsButton_Click(sender As Object, e As RoutedEventArgs)
            TryCast(Me.pivot.RowGroupsExpandBehavior, GroupsExpandBehavior).Expanded = False
            TryCast(Me.pivot.ColumnGroupsExpandBehavior, GroupsExpandBehavior).Expanded = False
            Me.pivot.DataProvider.Refresh()
        End Sub
        ' << radpivotgrid-features-expand-behavior-block_3-vb

    End Class
End Namespace
