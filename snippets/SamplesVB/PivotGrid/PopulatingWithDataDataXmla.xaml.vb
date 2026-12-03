Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Pivot.Core.Olap
Imports Telerik.Pivot.Xmla
Imports Telerik.Pivot.Core.Filtering

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class PopulatingWithDataDataXmla
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        Private radPivotFieldList1 As RadPivotFieldList = New RadPivotFieldList()
        Private radPivotGrid1 As RadPivotGrid = New RadPivotGrid()
        Private Sub Test1()

            ' >> radpivotgrid-populating-with-data-data-xmla-block_2-vb
            Dim cubeConnectionDetails As XmlaConnectionSettings = New XmlaConnectionSettings()
            cubeConnectionDetails.Cube = "LocalizedCube"
            cubeConnectionDetails.Database = "OrdersCube"
            cubeConnectionDetails.ServerAddress = "http://localhost/olap/msmdpump.dll"

            Dim localization As XmlaQueryProperty = New XmlaQueryProperty()
            localization.Name = "LocaleIdentifier"
            localization.Value = "1036"

            cubeConnectionDetails.QueryProperties.Add(localization)
            ' << radpivotgrid-populating-with-data-data-xmla-block_2-vb
            ' >> radpivotgrid-populating-with-data-data-xmla-block_4-vb
            Dim xmlaDataProvider As XmlaDataProvider = New XmlaDataProvider()
            Me.radPivotGrid.DataProvider = xmlaDataProvider
            Me.radPivotFieldList.DataProvider = xmlaDataProvider
            ' << radpivotgrid-populating-with-data-data-xmla-block_4-vb
        End Sub
        Private Sub Test2()



            ' >> radpivotgrid-populating-with-data-data-xmla-block_6-vb
            Dim cubeConnectionDetails As XmlaConnectionSettings = New XmlaConnectionSettings()
            cubeConnectionDetails.Cube = "Adventure Works"
            cubeConnectionDetails.Database = "Adventure Works DW 2008R2"
            cubeConnectionDetails.ServerAddress = "https://demos.telerik.com/olap/msmdpump.dll"

            Dim xmlaDataProvider As XmlaDataProvider = New XmlaDataProvider()
            xmlaDataProvider.ConnectionSettings = cubeConnectionDetails
            ' << radpivotgrid-populating-with-data-data-xmla-block_6-vb
        End Sub
        Private Sub Test3()

            ' >> radpivotgrid-populating-with-data-data-xmla-block_8-vb
            Dim rowGroupDescription1 As XmlaGroupDescription = New XmlaGroupDescription()
            rowGroupDescription1.MemberName = "[Date].[Calendar Year]"

            Dim columnGroupDescription1 As XmlaGroupDescription = New XmlaGroupDescription()
            columnGroupDescription1.MemberName = "[Promotion].[Promotion Category]"

            Dim aggregateDescription1 As XmlaAggregateDescription = New XmlaAggregateDescription()
            aggregateDescription1.MemberName = "[Measures].[Internet Order Quantity]"

            Dim xmlaDataProvider As XmlaDataProvider = New XmlaDataProvider()
            xmlaDataProvider.BeginInit()
            xmlaDataProvider.RowGroupDescriptions.Add(rowGroupDescription1)
            xmlaDataProvider.ColumnGroupDescriptions.Add(columnGroupDescription1)
            xmlaDataProvider.AggregateDescriptions.Add(aggregateDescription1)
            xmlaDataProvider.EndInit()
            ' << radpivotgrid-populating-with-data-data-xmla-block_8-vb
        End Sub
        Private Sub Test4()

            ' >> radpivotgrid-populating-with-data-data-xmla-block_10-vb
            Dim filterDescription As XmlaFilterDescription = New XmlaFilterDescription()
            filterDescription.MemberName = "[Date].[Calendar Year]"
            Dim condition As OlapSetCondition = New OlapSetCondition()
            condition.Comparison = SetComparison.Includes
            condition.Items.Add("[Date].[Calendar Year].&[2005]")
            filterDescription.Condition = condition
            ' << radpivotgrid-populating-with-data-data-xmla-block_10-vb
        End Sub
        Private Sub Test5()

            ' >> radpivotgrid-populating-with-data-data-xmla-block_12-vb
            Dim topFilterDescription As XmlaFilterDescription = New XmlaFilterDescription()
            topFilterDescription.MemberName = "[Date].[Calendar]"

            Dim condition1 As OlapSetCondition = New OlapSetCondition()
            condition1.Comparison = SetComparison.Includes
            condition1.Items.Add("[Date].[Calendar].[Calendar Year].&[2007]")
            Dim levelFilterDescription1 As XmlaLevelFilterDescription = New XmlaLevelFilterDescription()
            levelFilterDescription1.MemberName = "[Date].[Calendar].[Calendar Year]"
            levelFilterDescription1.Condition = condition1

            Dim condition2 As OlapSetCondition = New OlapSetCondition()
            condition2.Comparison = SetComparison.Includes
            condition2.Items.Add("[Date].[Calendar].[Calendar Semester].&[2007]&[2]")
            Dim levelFilterDescription2 As XmlaLevelFilterDescription = New XmlaLevelFilterDescription()
            levelFilterDescription2.MemberName = "[Date].[Calendar].[Calendar Semester]"
            levelFilterDescription2.Condition = condition2

            topFilterDescription.Levels.Add(levelFilterDescription1)
            topFilterDescription.Levels.Add(levelFilterDescription2)
            ' << radpivotgrid-populating-with-data-data-xmla-block_12-vb
        End Sub
    End Class
End Namespace
