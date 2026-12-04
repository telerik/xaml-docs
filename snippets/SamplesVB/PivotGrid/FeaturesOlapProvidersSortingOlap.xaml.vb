Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Adomd
Imports Telerik.Pivot.Xmla

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesOlapProvidersSortingOlap
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private pivot As RadPivotGrid = New RadPivotGrid()
        Private Sub Test1()

            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_2-vb
            Dim groupDescription As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription.MemberName = "[Product].[Category]"
            groupDescription.SortOrder = SortOrder.Descending
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_2-vb
        End Sub
        Private Sub Test2()
            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_4-vb
            Dim groupDescription As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription.MemberName = "[Product].[Category]"
            groupDescription.SortOrder = SortOrder.Descending
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_4-vb
        End Sub
        Private Sub Test3()
            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_6-vb
            Dim groupDescription As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription.MemberName = "[Product].[Category]"
            groupDescription.SortOrder = SortOrder.None
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_6-vb
        End Sub
        Private Sub Test4()
            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_8-vb
            Dim groupDescription As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription.MemberName = "[Product].[Category]"
            groupDescription.SortOrder = SortOrder.None
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_8-vb
        End Sub
        Private Sub Test5()
            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_10-vb
            Dim groupDescription As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription.MemberName = "[Product].[Category]"
            groupDescription.SortOrder = SortOrder.Ascending
            groupDescription.GroupComparer = New GrandTotalComparer() With {
                .AggregateIndex = 1
            }
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_10-vb
        End Sub
        Private Sub Test6()
            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_12-vb
            Dim groupDescription As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription.MemberName = "[Product].[Category]"
            groupDescription.SortOrder = SortOrder.Descending
            groupDescription.GroupComparer = New GrandTotalComparer() With {
                .AggregateIndex = 1
            }
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_12-vb
        End Sub
        Private Sub Test7()
            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_14-vb
            Dim groupDescription As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription.MemberName = "[Product].[Category]"
            groupDescription.SortOrder = SortOrder.Ascending
            groupDescription.GroupComparer = New OlapGroupComparer()
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_14-vb
        End Sub
        Private Sub Test8()
            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_16-vb
            Dim groupDescription As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription.MemberName = "[Product].[Category]"
            groupDescription.SortOrder = SortOrder.Descending
            groupDescription.GroupComparer = New OlapGroupComparer()
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_16-vb
        End Sub
        Private Sub Test9()
            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_18-vb
            Dim topGroupDescription As XmlaGroupDescription = New XmlaGroupDescription()
            topGroupDescription.MemberName = "[Date].[Calendar]"
            Dim levelGroupDescription1 As XmlaLevelGroupDescription = New XmlaLevelGroupDescription()
            levelGroupDescription1.MemberName = "[Date].[Calendar].[Calendar Year]"
            levelGroupDescription1.SortOrder = SortOrder.Descending
            topGroupDescription.Levels.Add(levelGroupDescription1)
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_18-vb
        End Sub
        Private Sub Test10()
            ' >> radpivotgrid-features-olap-providers-sorting-olap-block_20-vb
            Dim topGroupDescription As AdomdGroupDescription = New AdomdGroupDescription()
            topGroupDescription.MemberName = "[Date].[Calendar]"
            Dim levelGroupDescription1 As AdomdLevelGroupDescription = New AdomdLevelGroupDescription()
            levelGroupDescription1.MemberName = "[Date].[Calendar].[Calendar Year]"
            levelGroupDescription1.SortOrder = SortOrder.Descending
            topGroupDescription.Levels.Add(levelGroupDescription1)
            ' << radpivotgrid-features-olap-providers-sorting-olap-block_20-vb
        End Sub
    End Class
End Namespace
