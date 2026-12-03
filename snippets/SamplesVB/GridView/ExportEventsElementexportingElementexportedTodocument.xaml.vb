Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportEventsElementexportingElementexportedTodocument
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-export-events-elementexporting-elementexported-todocument-example_2_subscribe_to_events_from_the_code_behind-vb
            AddHandler Me.RadGridView1.ElementExportingToDocument, AddressOf Me.RadGridView1_ElementExportingToDocument
            AddHandler Me.RadGridView1.ElementExportedToDocument, AddressOf Me.RadGridView1_ElementExportedToDocument
            ' << radgridview-export-events-elementexporting-elementexported-todocument-example_2_subscribe_to_events_from_the_code_behind-vb
        End Sub

        Private Sub RadGridView1_ElementExportedToDocument(sender As Object, e As GridViewElementExportedToDocumentEventArgs)
            Throw New NotImplementedException()
        End Sub

        Private Sub RadGridView1_ElementExportingToDocument(sender As Object, e As GridViewElementExportingToDocumentEventArgs)
            Throw New NotImplementedException()
        End Sub

        Private Sub clubsGrid_InitializingExcelMLStyles_2(sender As Object, e As ExcelMLStylesEventArgs)
            ' >> radgridview-export-events-elementexporting-elementexported-todocument-example_6_define_a_style-vb
            Dim style As ExcelMLStyle = New ExcelMLStyle("0")
            style.Alignment.Horizontal = ExcelMLHorizontalAlignment.Automatic
            e.Styles.Add(style)
            ' << radgridview-export-events-elementexporting-elementexported-todocument-example_6_define_a_style-vb
        End Sub

        ' >> radgridview-export-events-elementexporting-elementexported-todocument-example_7_apply_a_style_before_exporting-vb
        Private Sub clubsGrid_InitializingExcelMLStyles_1(sender As Object, e As ExcelMLStylesEventArgs)
            Dim style As ExcelMLStyle = New ExcelMLStyle("0")

            ' Alignment
            style.Alignment.Horizontal = ExcelMLHorizontalAlignment.Automatic
            style.Alignment.Vertical = ExcelMLVerticalAlignment.Top
            style.Alignment.Indent = 5
            style.Alignment.Rotate = 0
            style.Alignment.ShrinkToFit = True
            style.Alignment.VerticalText = True
            style.Alignment.WrapText = True

            ' Font
            style.Font.Bold = True
            style.Font.Color = "Beige"
            style.Font.FontName = "Calibri"
            style.Font.Italic = True
            style.Font.Outline = True
            style.Font.Shadow = True
            style.Font.Size = 10
            style.Font.StrikeThrough = True
            style.Font.Underline = ExcelMLUnderline.Double

            ' Interior
            style.Interior.Color = "Green"
            style.Interior.Pattern = ExcelMLPattern.Solid
            style.Interior.PatternColor = "#FF0000"

            ' NumberFormat
            style.NumberFormat.Format = "00.00"

            e.Styles.Add(style)
        End Sub
        ' << radgridview-export-events-elementexporting-elementexported-todocument-example_7_apply_a_style_before_exporting-vb
    End Class
End Namespace
