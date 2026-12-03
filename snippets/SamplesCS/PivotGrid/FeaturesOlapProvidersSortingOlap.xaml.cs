using Telerik.Windows.Controls;
using System.Windows;
using System.Runtime.Serialization;
using Telerik.Pivot.Core;
using System.Collections.Generic;
using System;
using System.IO;
using System.Linq;
using Telerik.Windows.Persistence.Services;
using Telerik.Pivot.Adomd;
using Telerik.Windows.Persistence;
using Telerik.Pivot.Xmla;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesOlapProvidersSortingOlap : Window
    {
        public FeaturesOlapProvidersSortingOlap()
        {
            this.InitializeComponent();
        }

        RadPivotGrid pivot = new RadPivotGrid();
        void Test1()
        {

            // >> radpivotgrid-features-olap-providers-sorting-olap-block_2-cs
            XmlaGroupDescription groupDescription = new XmlaGroupDescription();
            groupDescription.MemberName = "[Product].[Category]";
            groupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Descending;
            // << radpivotgrid-features-olap-providers-sorting-olap-block_2-cs
        }
        void Test2()
        {
            // >> radpivotgrid-features-olap-providers-sorting-olap-block_4-cs
            AdomdGroupDescription groupDescription = new AdomdGroupDescription();
            groupDescription.MemberName = "[Product].[Category]";
            groupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Descending;
            // << radpivotgrid-features-olap-providers-sorting-olap-block_4-cs
        }
        void Test3()
        {
            // >> radpivotgrid-features-olap-providers-sorting-olap-block_6-cs
            XmlaGroupDescription groupDescription = new XmlaGroupDescription();
            groupDescription.MemberName = "[Product].[Category]";
            groupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.None;
            // << radpivotgrid-features-olap-providers-sorting-olap-block_6-cs
        }
        void Test4()
        {
            // >> radpivotgrid-features-olap-providers-sorting-olap-block_8-cs
            AdomdGroupDescription groupDescription = new AdomdGroupDescription();
            groupDescription.MemberName = "[Product].[Category]";
            groupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.None;
            // << radpivotgrid-features-olap-providers-sorting-olap-block_8-cs
        }
        void Test5()
        {
            // >> radpivotgrid-features-olap-providers-sorting-olap-block_10-cs
            XmlaGroupDescription groupDescription = new XmlaGroupDescription();
            groupDescription.MemberName = "[Product].[Category]";
            groupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Ascending;
            groupDescription.GroupComparer = new GrandTotalComparer() { AggregateIndex = 1 };
            // << radpivotgrid-features-olap-providers-sorting-olap-block_10-cs
        }
        void Test6()
        {
            // >> radpivotgrid-features-olap-providers-sorting-olap-block_12-cs
            AdomdGroupDescription groupDescription = new AdomdGroupDescription();
            groupDescription.MemberName = "[Product].[Category]";
            groupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Descending;
            groupDescription.GroupComparer = new GrandTotalComparer() { AggregateIndex = 1 };
            // << radpivotgrid-features-olap-providers-sorting-olap-block_12-cs
        }
        void Test7()
        {
            // >> radpivotgrid-features-olap-providers-sorting-olap-block_14-cs
            XmlaGroupDescription groupDescription = new XmlaGroupDescription();
            groupDescription.MemberName = "[Product].[Category]";
            groupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Ascending;
            groupDescription.GroupComparer = new OlapGroupComparer();
            // << radpivotgrid-features-olap-providers-sorting-olap-block_14-cs
        }
        void Test8()
        {
            // >> radpivotgrid-features-olap-providers-sorting-olap-block_16-cs
            AdomdGroupDescription groupDescription = new AdomdGroupDescription();
            groupDescription.MemberName = "[Product].[Category]";
            groupDescription.SortOrder = Telerik.Pivot.Core.SortOrder.Descending;
            groupDescription.GroupComparer = new OlapGroupComparer();
            // << radpivotgrid-features-olap-providers-sorting-olap-block_16-cs
        }
        void Test9()
        {
            // >> radpivotgrid-features-olap-providers-sorting-olap-block_18-cs
            XmlaGroupDescription topGroupDescription = new XmlaGroupDescription();
            topGroupDescription.MemberName = "[Date].[Calendar]";
            XmlaLevelGroupDescription levelGroupDescription1 = new XmlaLevelGroupDescription();
            levelGroupDescription1.MemberName = "[Date].[Calendar].[Calendar Year]";
            levelGroupDescription1.SortOrder = Telerik.Pivot.Core.SortOrder.Descending;
            topGroupDescription.Levels.Add(levelGroupDescription1);
            // << radpivotgrid-features-olap-providers-sorting-olap-block_18-cs
        }
        void Test10()
        {
            // >> radpivotgrid-features-olap-providers-sorting-olap-block_20-cs
            AdomdGroupDescription topGroupDescription = new AdomdGroupDescription();
            topGroupDescription.MemberName = "[Date].[Calendar]";
            AdomdLevelGroupDescription levelGroupDescription1 = new AdomdLevelGroupDescription();
            levelGroupDescription1.MemberName = "[Date].[Calendar].[Calendar Year]";
            levelGroupDescription1.SortOrder = Telerik.Pivot.Core.SortOrder.Descending;
            topGroupDescription.Levels.Add(levelGroupDescription1);
            // << radpivotgrid-features-olap-providers-sorting-olap-block_20-cs
        }
    }
}