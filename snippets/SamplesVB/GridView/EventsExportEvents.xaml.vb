Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports Telerik.Windows.Controls.GridView
Imports System
Imports System.Linq

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class EventsExportEvents
        Inherits Window
        Public Class Employee
            Public Property BirthDate As Date
            Public Property HireDate As Date
            Public Property City As String
            Public Property Address As String
            Public Property Notes As String
        End Class


        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-events-export-events-example_2_subscribe_to_events_from_the_code_behind-vb
            AddHandler Me.RadGridView1.ElementExporting, AddressOf Me.RadGridView1_ElementExporting
            AddHandler Me.RadGridView1.ElementExported, AddressOf Me.RadGridView1_ElementExported
            ' << radgridview-events-export-events-example_2_subscribe_to_events_from_the_code_behind-vb

        End Sub

        Private Sub RadGridView1_ElementExporting(sender As Object, e As GridViewElementExportingEventArgs)
        End Sub

        ' >> radgridview-events-export-events-example_3_add_row_details_to_the_exported_data-vb
        Private Sub RadGridView1_ElementExported(sender As Object, e As GridViewElementExportedEventArgs)
            If e.Element = ExportElement.Row Then
                Dim obj As Employee = TryCast(e.Context, Employee)
                If obj IsNot Nothing Then
                    e.Writer.Write(String.Format("<tr><td style=""background-color:#CCC;"" colspan=""{0}"">", CType(Me.RadGridView1.Columns, IEnumerable(Of GridViewColumn)).Count()))
                    e.Writer.Write(String.Format("<b>Birth date:</b> {0} <br />", obj.BirthDate))
                    e.Writer.Write(String.Format("<b>Hire date:</b> {0} <br />", obj.HireDate))
                    e.Writer.Write(String.Format("<b>Address:</b> {0} <br />", obj.Address))
                    e.Writer.Write(String.Format("<b>City:</b> {0} <br />", obj.City))
                    e.Writer.Write(String.Format("<b>Notes:</b> {0} <br />", obj.Notes))
                    e.Writer.Write("</td></tr>")
                End If
            End If
        End Sub
        ' << radgridview-events-export-events-example_3_add_row_details_to_the_exported_data-vb

        Private Sub clubsGrid_InitializingExcelMLStyles_2(sender As Object, e As ExcelMLStylesEventArgs)
            ' >> radgridview-events-export-events-example_4_define_a_style-vb
            Dim style As ExcelMLStyle = New ExcelMLStyle("0")
            style.Alignment.Horizontal = ExcelMLHorizontalAlignment.Automatic
            e.Styles.Add(style)
            ' << radgridview-events-export-events-example_4_define_a_style-vb
        End Sub

        ' >> radgridview-events-export-events-example_5_modify_the_style_before_exporting-vb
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
        ' << radgridview-events-export-events-example_5_modify_the_style_before_exporting-vb
    End Class
End Namespace
