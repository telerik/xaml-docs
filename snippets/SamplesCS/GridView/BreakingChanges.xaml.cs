using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class BreakingChanges : Window
    {
        public BreakingChanges()
        {
            this.InitializeComponent();
        }

        // >> radgridview-breaking-changes-replacing_the_gridviewexporteventargs_styling_with_the_gridviewelementexportingeventargs-cs
        // before
        private void radGrid_ElementExporting(object sender, GridViewElementExportingEventArgs e)
        {
            e.Background = Colors.Red;
            e.FontFamily = new FontFamily("Verdana");
            e.FontSize = 30;
            e.FontWeight = FontWeights.Bold;
            e.Foreground = Colors.Green;
            e.Height = 50;
            e.TextAlignment = TextAlignment.Center;
            e.VerticalAlignment = VerticalAlignment.Bottom;
        }

        // after
        private void clubsGrid_ElementExporting_1(object sender, GridViewElementExportingEventArgs e)
        {
            if (e.VisualParameters is GridViewHtmlVisualExportParameters)
            {
                var param = e.VisualParameters as GridViewHtmlVisualExportParameters;
                param.Background = Colors.Red;
                param.FontFamily = new FontFamily("Verdana");
                param.FontSize = 30;
                param.FontWeight = FontWeights.Bold;
                param.Foreground = Colors.Green;
                param.Height = 50;
                param.TextAlignment = TextAlignment.Center;
                param.VerticalAlignment = VerticalAlignment.Bottom;
                param.Width = 500;
            }
        }
        // << radgridview-breaking-changes-replacing_the_gridviewexporteventargs_styling_with_the_gridviewelementexportingeventargs-cs

        // >> radgridview-breaking-changes-accessing_the_columnfilterdescriptor_of_a_column-cs
        IColumnFilterDescriptor cfd = myColumnInstance.ColumnFilterDescriptor;
        // << radgridview-breaking-changes-accessing_the_columnfilterdescriptor_of_a_column-cs

        // >> radgridview-breaking-changes-filtering_a_column-cs
        // before	
        GridViewColumn ageColumn = this.radGridView.Columns["Age"];
        ColumnFilterDescriptor ageColumnFilter = new ColumnFilterDescriptor(ageColumn);
        ageColumnFilter.DistinctFilter.DistinctValues.Add(5);
        ageColumnFilter.FieldFilter.Filter1.Operator = FilterOperator.IsLessThan;
        ageColumnFilter.FieldFilter.Filter1.Value = 10;
        this.radGridView.FilterDescriptors.Add(ageColumnFilter);
        
        // after
        GridViewColumn ageColumn = this.radGridView.Columns["Age"];
        IColumnFilterDescriptor ageColumnFilter = ageColumn.ColumnFilterDescriptor;
        ageColumnFilter.SuspendNotifications();
        ageColumnFilter.DistinctFilter.AddDistinctValue(5);
        ageColumnFilter.FieldFilter.Filter1.Operator = FilterOperator.IsLessThan;
        ageColumnFilter.FieldFilter.Filter1.Value = 10;
        ageColumnFilter.ResumeNotifications()
        // << radgridview-breaking-changes-filtering_a_column-cs

        // >> radgridview-breaking-changes-clearing_all_radgridview_filters-cs
        // before
        this.radGridView.FilterDescriptors.Clear();
        
        // after
        this.radGridView.FilterDescriptors.SuspendNotifications();
        foreach (var column in this.radGridView.Columns)
        {
            column.ClearFilters();
        }
        this.radGridView.FilterDescriptors.ResumeNotifications();
        // << radgridview-breaking-changes-clearing_all_radgridview_filters-cs
        }
    }