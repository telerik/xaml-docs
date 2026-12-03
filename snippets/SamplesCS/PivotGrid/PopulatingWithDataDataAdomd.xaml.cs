using System.Windows;
using Telerik.Pivot.Adomd;
using Telerik.Pivot.Core.Filtering;
using Telerik.Pivot.Core.Olap;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class PopulatingWithDataDataAdomd : Window
    {
        public PopulatingWithDataDataAdomd()
        {
            this.InitializeComponent();
            // >> radpivotgrid-populating-with-data-data-adomd-block_2-cs
            AdomdDataProvider adomdDataProvider = new AdomdDataProvider();

            this.radPivotGrid.DataProvider = adomdDataProvider;
            this.radPivotFieldList.DataProvider = adomdDataProvider;
            // << radpivotgrid-populating-with-data-data-adomd-block_2-cs
        }


        void Test1()
        {
            // >> radpivotgrid-populating-with-data-data-adomd-block_4-cs
            AdomdConnectionSettings connectionSettings = new AdomdConnectionSettings();
            connectionSettings.Cube = "Adventure Works";
            connectionSettings.Database = "Adventure Works DW 2008R2";
            connectionSettings.ConnectionString = @"Provider=MSOLAP.5;Data Source=ServerName;Initial Catalog=Adventure Works DW 2008R2;User Id=domain\user;Password=myPassword;";
            AdomdDataProvider adomdDataProvider = new AdomdDataProvider();
            adomdDataProvider.ConnectionSettings = connectionSettings;
            // << radpivotgrid-populating-with-data-data-adomd-block_4-cs
        }
        void Test2()
        {
            // >> radpivotgrid-populating-with-data-data-adomd-block_6-cs
            AdomdGroupDescription rowGroupDescription1 = new AdomdGroupDescription();
            rowGroupDescription1.MemberName = "[Date].[Calendar Year]";
            AdomdGroupDescription columnGropuDescription1 = new AdomdGroupDescription();
            columnGropuDescription1.MemberName = "[Promotion].[Promotion Category]";
            AdomdAggregateDescription aggregateDescription1 = new AdomdAggregateDescription();
            aggregateDescription1.MemberName = "[Measures].[Internet Order Quantity]";

            AdomdDataProvider adomdDataProvider = new AdomdDataProvider();
            adomdDataProvider.BeginInit();
            adomdDataProvider.RowGroupDescriptions.Add(rowGroupDescription1);
            adomdDataProvider.ColumnGroupDescriptions.Add(columnGropuDescription1);
            adomdDataProvider.AggregateDescriptions.Add(aggregateDescription1);
            adomdDataProvider.EndInit();
            // << radpivotgrid-populating-with-data-data-adomd-block_6-cs
        }
        void Test3()
        {


            // >> radpivotgrid-populating-with-data-data-adomd-block_8-cs
            OlapSetCondition condition = new OlapSetCondition();
            condition.Comparison = SetComparison.Includes;
            condition.Items.Add("[Date].[Calendar Year].&[2005]");
            AdomdFilterDescription filterDescription = new AdomdFilterDescription();
            filterDescription.MemberName = "[Date].[Calendar Year]";
            filterDescription.Condition = condition;
            // << radpivotgrid-populating-with-data-data-adomd-block_8-cs
        }
        void Test4()
        {
            // >> radpivotgrid-populating-with-data-data-adomd-block_10-cs
            AdomdFilterDescription topFilterDescription = new AdomdFilterDescription();
            topFilterDescription.MemberName = "[Date].[Calendar]";

            OlapSetCondition condition1 = new OlapSetCondition();
            condition1.Comparison = SetComparison.Includes;
            condition1.Items.Add("[Date].[Calendar].[Calendar Year].&[2007]");
            AdomdLevelFilterDescription levelFilterDescription1 = new AdomdLevelFilterDescription();
            levelFilterDescription1.MemberName = "[Date].[Calendar].[Calendar Year]";
            levelFilterDescription1.Condition = condition1;

            OlapSetCondition condition2 = new OlapSetCondition();
            condition2.Comparison = SetComparison.Includes;
            condition2.Items.Add("[Date].[Calendar].[Calendar Semester].&[2007]&[2]");
            AdomdLevelFilterDescription levelFilterDescription2 = new AdomdLevelFilterDescription();
            levelFilterDescription2.MemberName = "[Date].[Calendar].[Calendar Semester]";
            levelFilterDescription2.Condition = condition2;
            topFilterDescription.Levels.Add(levelFilterDescription1);
            topFilterDescription.Levels.Add(levelFilterDescription2);
            // << radpivotgrid-populating-with-data-data-adomd-block_10-cs
        }
    }
}