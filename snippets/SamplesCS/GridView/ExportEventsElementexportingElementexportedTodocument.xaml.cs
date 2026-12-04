using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.GridView;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class ExportEventsElementexportingElementexportedTodocument : Window
    {
        public ExportEventsElementexportingElementexportedTodocument()
        {
            this.InitializeComponent();
            // >> radgridview-export-events-elementexporting-elementexported-todocument-example_2_subscribe_to_events_from_the_code_behind-cs
            RadGridView1.ElementExportingToDocument += RadGridView1_ElementExportingToDocument;
            RadGridView1.ElementExportedToDocument += RadGridView1_ElementExportedToDocument;
            // << radgridview-export-events-elementexporting-elementexported-todocument-example_2_subscribe_to_events_from_the_code_behind-cs
        }

        private void RadGridView1_ElementExportedToDocument(object sender, GridViewElementExportedToDocumentEventArgs e)
        {
            throw new System.NotImplementedException();
        }

        private void RadGridView1_ElementExportingToDocument(object sender, GridViewElementExportingToDocumentEventArgs e)
        {
            throw new System.NotImplementedException();
        }

        private void clubsGrid_InitializingExcelMLStyles_2(object sender, ExcelMLStylesEventArgs e)
        {
            // >> radgridview-export-events-elementexporting-elementexported-todocument-example_6_define_a_style-cs
            ExcelMLStyle style = new ExcelMLStyle("0");
            style.Alignment.Horizontal = ExcelMLHorizontalAlignment.Automatic;
            e.Styles.Add(style);
            // << radgridview-export-events-elementexporting-elementexported-todocument-example_6_define_a_style-cs
        }

        // >> radgridview-export-events-elementexporting-elementexported-todocument-example_7_apply_a_style_before_exporting-cs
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
        // << radgridview-export-events-elementexporting-elementexported-todocument-example_7_apply_a_style_before_exporting-cs
    }
}