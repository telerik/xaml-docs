using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportEventsElementexportingElementexported : Window
    {
        public class Employee
        {
            public DateTime BirthDate { get; internal set; }
            public DateTime HireDate { get; internal set; }
            public string Address { get; internal set; }
            public string City { get; internal set; }
            public string Notes { get; internal set; }

        }

        public ExportEventsElementexportingElementexported()
        {
            this.InitializeComponent();

            // >> radgridview-export-events-elementexporting-elementexported-example_2_subscribe_to_events_from_the_code_behind-cs
            RadGridView1.ElementExporting += RadGridView1_ElementExporting;
            RadGridView1.ElementExported += RadGridView1_ElementExported;
            // << radgridview-export-events-elementexporting-elementexported-example_2_subscribe_to_events_from_the_code_behind-cs
        }

        private void RadGridView1_ElementExporting(object sender, GridViewElementExportingEventArgs e)
        {
            throw new NotImplementedException();
        }

        // >> radgridview-export-events-elementexporting-elementexported-example_4_add_row_details_to_the_exported_data_with_exportformat_html-cs
        private void RadGridView1_ElementExported(object sender, GridViewElementExportedEventArgs e)
        {
            if (e.Element == ExportElement.Row)
            {
                Employee obj = e.Context as Employee;
                if (obj != null)
                {
                    e.Writer.Write(String.Format(@"<tr><td style=""background-color:#CCC;"" colspan=""{0}"">",
                        ((IEnumerable<Telerik.Windows.Controls.GridViewColumn>)RadGridView1.Columns).Count()));
                    e.Writer.Write(String.Format(@"<b>Birth date:</b> {0} <br />", obj.BirthDate));
                    e.Writer.Write(String.Format(@"<b>Hire date:</b> {0} <br />", obj.HireDate));
                    e.Writer.Write(String.Format(@"<b>Address:</b> {0} <br />", obj.Address));
                    e.Writer.Write(String.Format(@"<b>City:</b> {0} <br />", obj.City));
                    e.Writer.Write(String.Format(@"<b>Notes:</b> {0} <br />", obj.Notes));
                    e.Writer.Write("</td></tr>");
                }
            }
        }
        // << radgridview-export-events-elementexporting-elementexported-example_4_add_row_details_to_the_exported_data_with_exportformat_html-cs
        
        private void clubsGrid_InitializingExcelMLStyles_2(object sender, ExcelMLStylesEventArgs e)
        {
            // >> radgridview-export-events-elementexporting-elementexported-example_6_define_a_style-cs
            ExcelMLStyle style = new ExcelMLStyle("0");
            style.Alignment.Horizontal = ExcelMLHorizontalAlignment.Automatic;
            e.Styles.Add(style);
            // << radgridview-export-events-elementexporting-elementexported-example_6_define_a_style-cs
        }

        // >> radgridview-export-events-elementexporting-elementexported-example_7_apply_a_style_before_exporting-cs
        private void clubsGrid_InitializingExcelMLStyles_1(object sender, ExcelMLStylesEventArgs e)
        {
            ExcelMLStyle style = new ExcelMLStyle("0");

            // Alignment
            style.Alignment.Horizontal = ExcelMLHorizontalAlignment.Automatic;
            style.Alignment.Vertical = ExcelMLVerticalAlignment.Top;
            style.Alignment.Indent = 5;
            style.Alignment.Rotate = 0;
            style.Alignment.ShrinkToFit = true;
            style.Alignment.VerticalText = true;
            style.Alignment.WrapText = true;

            // Font
            style.Font.Bold = true;
            style.Font.Color = "Beige";
            style.Font.FontName = "Calibri";
            style.Font.Italic = true;
            style.Font.Outline = true;
            style.Font.Shadow = true;
            style.Font.Size = 10;
            style.Font.StrikeThrough = true;
            style.Font.Underline = ExcelMLUnderline.Double;

            // Interior
            style.Interior.Color = "Green";
            style.Interior.Pattern = ExcelMLPattern.Solid;
            style.Interior.PatternColor = "#FF0000";

            // NumberFormat
            style.NumberFormat.Format = "00.00";

            e.Styles.Add(style);
        }
        // << radgridview-export-events-elementexporting-elementexported-example_7_apply_a_style_before_exporting-cs
    }
}