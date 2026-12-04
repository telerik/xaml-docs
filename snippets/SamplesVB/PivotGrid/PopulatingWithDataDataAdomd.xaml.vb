Imports System.Windows
Imports Telerik.Pivot.Adomd
Imports Telerik.Pivot.Core.Filtering
Imports Telerik.Pivot.Core.Olap

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class PopulatingWithDataDataAdomd
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-populating-with-data-data-adomd-block_2-vb
            Dim adomdDataProvider As AdomdDataProvider = New AdomdDataProvider()

            Me.radPivotGrid.DataProvider = adomdDataProvider
            Me.radPivotFieldList.DataProvider = adomdDataProvider
            ' << radpivotgrid-populating-with-data-data-adomd-block_2-vb
        End Sub


        Private Sub Test1()
            ' >> radpivotgrid-populating-with-data-data-adomd-block_4-vb
            Dim connectionSettings As AdomdConnectionSettings = New AdomdConnectionSettings()
            connectionSettings.Cube = "Adventure Works"
            connectionSettings.Database = "Adventure Works DW 2008R2"
            connectionSettings.ConnectionString = "Provider=MSOLAP.5;Data Source=ServerName;Initial Catalog=Adventure Works DW 2008R2;User Id=domain\user;Password=myPassword;"
            Dim adomdDataProvider As AdomdDataProvider = New AdomdDataProvider()
            adomdDataProvider.ConnectionSettings = connectionSettings
            ' << radpivotgrid-populating-with-data-data-adomd-block_4-vb
        End Sub
        Private Sub Test2()
            ' >> radpivotgrid-populating-with-data-data-adomd-block_6-vb
            Dim rowGroupDescription1 As AdomdGroupDescription = New AdomdGroupDescription()
            rowGroupDescription1.MemberName = "[Date].[Calendar Year]"
            Dim columnGropuDescription1 As AdomdGroupDescription = New AdomdGroupDescription()
            columnGropuDescription1.MemberName = "[Promotion].[Promotion Category]"
            Dim aggregateDescription1 As AdomdAggregateDescription = New AdomdAggregateDescription()
            aggregateDescription1.MemberName = "[Measures].[Internet Order Quantity]"

            Dim adomdDataProvider As AdomdDataProvider = New AdomdDataProvider()
            adomdDataProvider.BeginInit()
            adomdDataProvider.RowGroupDescriptions.Add(rowGroupDescription1)
            adomdDataProvider.ColumnGroupDescriptions.Add(columnGropuDescription1)
            adomdDataProvider.AggregateDescriptions.Add(aggregateDescription1)
            adomdDataProvider.EndInit()
            ' << radpivotgrid-populating-with-data-data-adomd-block_6-vb
        End Sub
        Private Sub Test3()


            ' >> radpivotgrid-populating-with-data-data-adomd-block_8-vb
            Dim condition As OlapSetCondition = New OlapSetCondition()
            condition.Comparison = SetComparison.Includes
            condition.Items.Add("[Date].[Calendar Year].&[2005]")
            Dim filterDescription As AdomdFilterDescription = New AdomdFilterDescription()
            filterDescription.MemberName = "[Date].[Calendar Year]"
            filterDescription.Condition = condition
            ' << radpivotgrid-populating-with-data-data-adomd-block_8-vb
        End Sub
        Private Sub Test4()
            ' >> radpivotgrid-populating-with-data-data-adomd-block_10-vb
            Dim topFilterDescription As AdomdFilterDescription = New AdomdFilterDescription()
            topFilterDescription.MemberName = "[Date].[Calendar]"

            Dim condition1 As OlapSetCondition = New OlapSetCondition()
            condition1.Comparison = SetComparison.Includes
            condition1.Items.Add("[Date].[Calendar].[Calendar Year].&[2007]")
            Dim levelFilterDescription1 As AdomdLevelFilterDescription = New AdomdLevelFilterDescription()
            levelFilterDescription1.MemberName = "[Date].[Calendar].[Calendar Year]"
            levelFilterDescription1.Condition = condition1

            Dim condition2 As OlapSetCondition = New OlapSetCondition()
            condition2.Comparison = SetComparison.Includes
            condition2.Items.Add("[Date].[Calendar].[Calendar Semester].&[2007]&[2]")
            Dim levelFilterDescription2 As AdomdLevelFilterDescription = New AdomdLevelFilterDescription()
            levelFilterDescription2.MemberName = "[Date].[Calendar].[Calendar Semester]"
            levelFilterDescription2.Condition = condition2
            topFilterDescription.Levels.Add(levelFilterDescription1)
            topFilterDescription.Levels.Add(levelFilterDescription2)
            ' << radpivotgrid-populating-with-data-data-adomd-block_10-vb
        End Sub
    End Class
End Namespace
