Imports System.Windows
Imports Telerik.Pivot.Adomd
Imports Telerik.Pivot.Core.Filtering
Imports Telerik.Pivot.Core.Olap
Imports Telerik.Pivot.Xmla

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesOlapProvidersFilteringOlap
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-olap-providers-filtering-olap-block_2-vb
            Dim groupDescription1 As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription1.MemberName = "[Promotion].[Promotion Category]"
            Dim labelGroupFilter1 As OlapLabelGroupFilter = New OlapLabelGroupFilter()
            labelGroupFilter1.Condition = New OlapTextCondition() With {
                .Comparison = TextComparison.Contains,
                .Pattern = "C"
            }
            groupDescription1.GroupFilter = labelGroupFilter1

            Dim groupDescription2 As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription2.MemberName = "[Product].[Category]"
            Dim labelGroupFilter2 As OlapLabelGroupFilter = New OlapLabelGroupFilter()
            labelGroupFilter2.Condition = New OlapComparisonCondition() With {
                .Condition = Comparison.Equals,
                .Than = "[Product].[Category].&[3]"
            }
            groupDescription2.GroupFilter = labelGroupFilter2
            ' << radpivotgrid-features-olap-providers-filtering-olap-block_2-vb
        End Sub


        Private Sub Test1()
            ' >> radpivotgrid-features-olap-providers-filtering-olap-block_4-vb
            Dim groupDescription1 As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription1.MemberName = "[Promotion].[Promotion Category]"
            Dim labelGroupFilter1 As OlapLabelGroupFilter = New OlapLabelGroupFilter()
            labelGroupFilter1.Condition = New OlapTextCondition() With {
                .Comparison = TextComparison.Contains,
                .Pattern = "C"
            }
            groupDescription1.GroupFilter = labelGroupFilter1

            Dim groupDescription2 As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription2.MemberName = "[Product].[Category]"
            Dim labelGroupFilter2 As OlapLabelGroupFilter = New OlapLabelGroupFilter()
            labelGroupFilter2.Condition = New OlapComparisonCondition() With {
                .Condition = Comparison.Equals,
                .Than = "[Product].[Category].&[3]"
            }
            groupDescription2.GroupFilter = labelGroupFilter2
            ' << radpivotgrid-features-olap-providers-filtering-olap-block_4-vb
        End Sub

        Private Sub Test3()
            ' >> radpivotgrid-features-olap-providers-filtering-olap-block_6-vb
            Dim groupDescription As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription.MemberName = "[Promotion].[Promotions]"

            Dim levelGroupDescription1 As XmlaLevelGroupDescription = New XmlaLevelGroupDescription()
            levelGroupDescription1.MemberName = "[Promotion].[Promotions].[Category]"
            Dim labelGroupFilter1 As OlapLabelGroupFilter = New OlapLabelGroupFilter()
            labelGroupFilter1.Condition = New OlapTextCondition() With {
                .Comparison = TextComparison.Contains,
                .Pattern = "E"
            }
            levelGroupDescription1.GroupFilter = labelGroupFilter1
            groupDescription.Levels.Add(levelGroupDescription1)

            Dim levelGroupDescription2 As XmlaLevelGroupDescription = New XmlaLevelGroupDescription()
            levelGroupDescription2.MemberName = "[Promotion].[Promotions].[Type]"
            Dim labelGroupFilter2 As OlapLabelGroupFilter = New OlapLabelGroupFilter()
            labelGroupFilter2.Condition = New OlapComparisonCondition() With {
                .Condition = Comparison.Equals,
                .Than = "[Promotion].[Promotions].[Category].&[Reseller].&[Excess Inventory]"
            }
            levelGroupDescription2.GroupFilter = labelGroupFilter2
            groupDescription.Levels.Add(levelGroupDescription2)
            ' << radpivotgrid-features-olap-providers-filtering-olap-block_6-vb
        End Sub

        Private Sub Test5()
            ' >> radpivotgrid-features-olap-providers-filtering-olap-block_8-vb
            Dim groupDescription As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription.MemberName = "[Promotion].[Promotions]"

            Dim levelGroupDescription1 As AdomdLevelGroupDescription = New AdomdLevelGroupDescription()
            levelGroupDescription1.MemberName = "[Promotion].[Promotions].[Category]"
            Dim labelGroupFilter1 As OlapLabelGroupFilter = New OlapLabelGroupFilter()
            labelGroupFilter1.Condition = New OlapTextCondition() With {
                .Comparison = TextComparison.Contains,
                .Pattern = "E"
            }
            levelGroupDescription1.GroupFilter = labelGroupFilter1
            groupDescription.Levels.Add(levelGroupDescription1)

            Dim levelGroupDescription2 As AdomdLevelGroupDescription = New AdomdLevelGroupDescription()
            levelGroupDescription2.MemberName = "[Promotion].[Promotions].[Type]"
            Dim labelGroupFilter2 As OlapLabelGroupFilter = New OlapLabelGroupFilter()
            labelGroupFilter2.Condition = New OlapComparisonCondition() With {
                .Condition = Comparison.Equals,
                .Than = "[Promotion].[Promotions].[Category].&[Reseller].&[Excess Inventory]"
            }
            levelGroupDescription2.GroupFilter = labelGroupFilter2
            groupDescription.Levels.Add(levelGroupDescription2)
            ' << radpivotgrid-features-olap-providers-filtering-olap-block_8-vb
        End Sub

        Private Sub Test6()
            ' >> radpivotgrid-features-olap-providers-filtering-olap-block_10-vb
            Dim groupDescription1 As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription1.MemberName = "[Promotion].[Promotion Category]"
            Dim valueGroupFilter1 As OlapValueGroupFilter = New OlapValueGroupFilter()
            valueGroupFilter1.AggregateIndex = 1
            valueGroupFilter1.Condition = New OlapIntervalCondition() With {
                .Condition = IntervalComparison.IsBetween,
                .From = 1000,
                .[To] = 5000
            }
            groupDescription1.GroupFilter = valueGroupFilter1

            Dim groupDescription2 As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription2.MemberName = "[Product].[Category]"
            Dim valueGroupFilter2 As OlapValueGroupFilter = New OlapValueGroupFilter()
            valueGroupFilter2.AggregateIndex = 0
            valueGroupFilter2.Condition = New OlapComparisonCondition() With {
                .Condition = Comparison.IsGreaterThan,
                .Than = 50000
            }
            groupDescription2.GroupFilter = valueGroupFilter2
            ' << radpivotgrid-features-olap-providers-filtering-olap-block_10-vb
        End Sub

        Private Sub Test7()

            ' >> radpivotgrid-features-olap-providers-filtering-olap-block_12-vb
            Dim groupDescription1 As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription1.MemberName = "[Promotion].[Promotion Category]"
            Dim valueGroupFilter1 As OlapValueGroupFilter = New OlapValueGroupFilter()
            valueGroupFilter1.AggregateIndex = 1
            valueGroupFilter1.Condition = New OlapIntervalCondition() With {
                .Condition = IntervalComparison.IsBetween,
                .From = 1000,
                .[To] = 5000
            }
            groupDescription1.GroupFilter = valueGroupFilter1

            Dim groupDescription2 As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription2.MemberName = "[Product].[Category]"
            Dim valueGroupFilter2 As OlapValueGroupFilter = New OlapValueGroupFilter()
            valueGroupFilter2.AggregateIndex = 0
            valueGroupFilter2.Condition = New OlapComparisonCondition() With {
                .Condition = Comparison.IsGreaterThan,
                .Than = 50000
            }
            groupDescription2.GroupFilter = valueGroupFilter2
            ' << radpivotgrid-features-olap-providers-filtering-olap-block_12-vb
        End Sub
        Private Sub Test8()
            ' >> radpivotgrid-features-olap-providers-filtering-olap-block_14-vb
            Dim groupDescription As XmlaGroupDescription = New XmlaGroupDescription()
            groupDescription.MemberName = "[Promotion].[Promotions]"

            Dim levelGroupDescription1 As XmlaLevelGroupDescription = New XmlaLevelGroupDescription()
            levelGroupDescription1.MemberName = "[Promotion].[Promotions].[Category]"
            Dim valueGroupFilter1 As OlapValueGroupFilter = New OlapValueGroupFilter()
            valueGroupFilter1.AggregateIndex = 1
            valueGroupFilter1.Condition = New OlapIntervalCondition() With {
                .Condition = IntervalComparison.IsBetween,
                .From = 900,
                .[To] = 1000
            }
            levelGroupDescription1.GroupFilter = valueGroupFilter1
            groupDescription.Levels.Add(levelGroupDescription1)

            Dim levelGroupDescription2 As XmlaLevelGroupDescription = New XmlaLevelGroupDescription()
            levelGroupDescription2.MemberName = "[Promotion].[Promotions].[Type]"
            Dim valueGroupFilter2 As OlapValueGroupFilter = New OlapValueGroupFilter()
            valueGroupFilter2.AggregateIndex = 0
            valueGroupFilter2.Condition = New OlapComparisonCondition() With {
                .Condition = Comparison.IsGreaterThan,
                .Than = 300
            }
            levelGroupDescription2.GroupFilter = valueGroupFilter2
            groupDescription.Levels.Add(levelGroupDescription2)
            ' << radpivotgrid-features-olap-providers-filtering-olap-block_14-vb
        End Sub
        Private Sub Test9()
            ' >> radpivotgrid-features-olap-providers-filtering-olap-block_16-vb
            Dim groupDescription As AdomdGroupDescription = New AdomdGroupDescription()
            groupDescription.MemberName = "[Promotion].[Promotions]"

            Dim levelGroupDescription1 As AdomdLevelGroupDescription = New AdomdLevelGroupDescription()
            levelGroupDescription1.MemberName = "[Promotion].[Promotions].[Category]"
            Dim valueGroupFilter1 As OlapValueGroupFilter = New OlapValueGroupFilter()
            valueGroupFilter1.AggregateIndex = 1
            valueGroupFilter1.Condition = New OlapIntervalCondition() With {
                .Condition = IntervalComparison.IsBetween,
                .From = 900,
                .[To] = 1000
            }
            levelGroupDescription1.GroupFilter = valueGroupFilter1
            groupDescription.Levels.Add(levelGroupDescription1)

            Dim levelGroupDescription2 As AdomdLevelGroupDescription = New AdomdLevelGroupDescription()
            levelGroupDescription2.MemberName = "[Promotion].[Promotions].[Type]"
            Dim valueGroupFilter2 As OlapValueGroupFilter = New OlapValueGroupFilter()
            valueGroupFilter2.AggregateIndex = 0
            valueGroupFilter2.Condition = New OlapComparisonCondition() With {
                .Condition = Comparison.IsGreaterThan,
                .Than = 300
            }
            levelGroupDescription2.GroupFilter = valueGroupFilter2
            groupDescription.Levels.Add(levelGroupDescription2)
            ' << radpivotgrid-features-olap-providers-filtering-olap-block_16-vb
        End Sub
    End Class
End Namespace
