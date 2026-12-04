Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.GridView

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportEventsElementexportingElementexported
        Inherits System.Windows.Window
        Public Class Employee
            Private _BirthDate As System.DateTime, _HireDate As System.DateTime, _Address As String, _City As String, _Notes As String

            Public Property BirthDate As System.DateTime
                Get
                    Return _BirthDate
                End Get
                Friend Set(value As System.DateTime)
                    _BirthDate = value
                End Set
            End Property

            Public Property HireDate As System.DateTime
                Get
                    Return _HireDate
                End Get
                Friend Set(value As System.DateTime)
                    _HireDate = value
                End Set
            End Property

            Public Property Address As String
                Get
                    Return _Address
                End Get
                Friend Set(value As String)
                    _Address = value
                End Set
            End Property

            Public Property City As String
                Get
                    Return _City
                End Get
                Friend Set(value As String)
                    _City = value
                End Set
            End Property

            Public Property Notes As String
                Get
                    Return _Notes
                End Get
                Friend Set(value As String)
                    _Notes = value
                End Set
            End Property

        End Class

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-export-events-elementexporting-elementexported-example_2_subscribe_to_events_from_the_code_behind-vb
            AddHandler Me.RadGridView1.ElementExporting, AddressOf Me.RadGridView1_ElementExporting
            AddHandler Me.RadGridView1.ElementExported, AddressOf Me.RadGridView1_ElementExported
            ' << radgridview-export-events-elementexporting-elementexported-example_2_subscribe_to_events_from_the_code_behind-vb
        End Sub

        Private Sub RadGridView1_ElementExporting(sender As Object, e As Telerik.Windows.Controls.GridViewElementExportingEventArgs)
            Throw New System.NotImplementedException()
        End Sub

        ' >> radgridview-export-events-elementexporting-elementexported-example_4_add_row_details_to_the_exported_data_with_exportformat_html-vb
        Private Sub RadGridView1_ElementExported(sender As Object, e As Telerik.Windows.Controls.GridViewElementExportedEventArgs)
            If e.Element = Telerik.Windows.Controls.ExportElement.Row Then
                Dim obj As WpfApplication.SamplesCS.GridView.ExportEventsElementexportingElementexported.Employee = TryCast(e.Context, WpfApplication.SamplesCS.GridView.ExportEventsElementexportingElementexported.Employee)
                If obj IsNot Nothing Then
                    e.Writer.Write(System.[String].Format("<tr><td style=""background-color:#CCC;"" colspan=""{0}"">", CType(Me.RadGridView1.Columns, System.Collections.Generic.IEnumerable(Of Telerik.Windows.Controls.GridViewColumn)).Count()))
                    e.Writer.Write(System.[String].Format("<b>Birth date:</b> {0} <br />", obj.BirthDate))
                    e.Writer.Write(System.[String].Format("<b>Hire date:</b> {0} <br />", obj.HireDate))
                    e.Writer.Write(System.[String].Format("<b>Address:</b> {0} <br />", obj.Address))
                    e.Writer.Write(System.[String].Format("<b>City:</b> {0} <br />", obj.City))
                    e.Writer.Write(System.[String].Format("<b>Notes:</b> {0} <br />", obj.Notes))
                    e.Writer.Write("</td></tr>")
                End If
            End If
        End Sub
        ' << radgridview-export-events-elementexporting-elementexported-example_4_add_row_details_to_the_exported_data_with_exportformat_html-vb

        Private Sub clubsGrid_InitializingExcelMLStyles_2(sender As Object, e As Telerik.Windows.Controls.GridView.ExcelMLStylesEventArgs)
            ' >> radgridview-export-events-elementexporting-elementexported-example_6_define_a_style-vb
            Dim style As Telerik.Windows.Controls.GridView.ExcelMLStyle = New Telerik.Windows.Controls.GridView.ExcelMLStyle("0")
            style.Alignment.Horizontal = Telerik.Windows.Controls.GridView.ExcelMLHorizontalAlignment.Automatic
            e.Styles.Add(style)
            ' << radgridview-export-events-elementexporting-elementexported-example_6_define_a_style-vb
        End Sub

        ' >> radgridview-export-events-elementexporting-elementexported-example_7_apply_a_style_before_exporting-vb
        Private Sub clubsGrid_InitializingExcelMLStyles_1(sender As Object, e As Telerik.Windows.Controls.GridView.ExcelMLStylesEventArgs)
            Dim style As Telerik.Windows.Controls.GridView.ExcelMLStyle = New Telerik.Windows.Controls.GridView.ExcelMLStyle("0")

            ' Alignment
            style.Alignment.Horizontal = Telerik.Windows.Controls.GridView.ExcelMLHorizontalAlignment.Automatic
            style.Alignment.Vertical = Telerik.Windows.Controls.GridView.ExcelMLVerticalAlignment.Top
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
            style.Font.Underline = Telerik.Windows.Controls.GridView.ExcelMLUnderline.[Double]

            ' Interior
            style.Interior.Color = "Green"
            style.Interior.Pattern = Telerik.Windows.Controls.GridView.ExcelMLPattern.Solid
            style.Interior.PatternColor = "#FF0000"

            ' NumberFormat
            style.NumberFormat.Format = "00.00"

            e.Styles.Add(style)
        End Sub
        ' << radgridview-export-events-elementexporting-elementexported-example_7_apply_a_style_before_exporting-vb
    End Class
End Namespace
