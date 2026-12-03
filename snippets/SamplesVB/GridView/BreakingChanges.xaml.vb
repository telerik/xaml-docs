Imports Telerik.Windows.Controls.GridView
Imports Telerik.Windows.Data
Imports System.Windows
Imports Telerik.Windows.Controls
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class BreakingChanges
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-breaking-changes-replacing_the_gridviewexporteventargs_styling_with_the_gridviewelementexportingeventargs-vb
        ' before
        Private Sub radGrid_ElementExporting(sender As Object, e As GridViewElementExportingEventArgs)
            e.Background = Colors.Red
            e.FontFamily = New FontFamily("Verdana")
            e.FontSize = 30
            e.FontWeight = FontWeights.Bold
            e.Foreground = Colors.Green
            e.Height = 50
            e.TextAlignment = TextAlignment.Center
            e.VerticalAlignment = VerticalAlignment.Bottom
        End Sub

        ' after
        Private Sub clubsGrid_ElementExporting_1(sender As Object, e As GridViewElementExportingEventArgs)
            If TypeOf e.VisualParameters Is GridViewHtmlVisualExportParameters Then
                Dim param = TryCast(e.VisualParameters, GridViewHtmlVisualExportParameters)
                param.Background = Colors.Red
                param.FontFamily = New FontFamily("Verdana")
                param.FontSize = 30
                param.FontWeight = FontWeights.Bold
                param.Foreground = Colors.Green
                param.Height = 50
                param.TextAlignment = TextAlignment.Center
                param.VerticalAlignment = VerticalAlignment.Bottom
                param.Width = 500
            End If
        End Sub
        ' << radgridview-breaking-changes-replacing_the_gridviewexporteventargs_styling_with_the_gridviewelementexportingeventargs-vb

        Private Sub ReadFilterDescriptor(myColumnInstance As GridViewColumn)
            ' >> radgridview-breaking-changes-accessing_the_columnfilterdescriptor_of_a_column-vb
            Dim cfd As IColumnFilterDescriptor = myColumnInstance.ColumnFilterDescriptor
            ' << radgridview-breaking-changes-accessing_the_columnfilterdescriptor_of_a_column-vb
        End Sub

        Private Sub FilterColumn(radGridView As RadGridView)
            ' >> radgridview-breaking-changes-filtering_a_column-vb
            ' before
            Dim ageColumn As GridViewColumn = radGridView.Columns("Age")
            Dim legacyFilter As New ColumnFilterDescriptor(ageColumn)
            legacyFilter.DistinctFilter.DistinctValues.Add(5)
            legacyFilter.FieldFilter.Filter1.Operator = FilterOperator.IsLessThan
            legacyFilter.FieldFilter.Filter1.Value = 10
            radGridView.FilterDescriptors.Add(legacyFilter)

            ' after
            Dim ageColumnFilter As IColumnFilterDescriptor = ageColumn.ColumnFilterDescriptor
            ageColumnFilter.SuspendNotifications()
            ageColumnFilter.DistinctFilter.AddDistinctValue(5)
            ageColumnFilter.FieldFilter.Filter1.Operator = FilterOperator.IsLessThan
            ageColumnFilter.FieldFilter.Filter1.Value = 10
            ageColumnFilter.ResumeNotifications()
            ' << radgridview-breaking-changes-filtering_a_column-vb
        End Sub

        Private Sub ClearFilters(radGridView As RadGridView)
            ' >> radgridview-breaking-changes-clearing_all_radgridview_filters-vb
            ' before
            radGridView.FilterDescriptors.Clear()

            ' after
            radGridView.FilterDescriptors.SuspendNotifications()
            For Each column In radGridView.Columns
                column.ClearFilters()
            Next
            radGridView.FilterDescriptors.ResumeNotifications()
            ' << radgridview-breaking-changes-clearing_all_radgridview_filters-vb
        End Sub
        Private ReadOnly Property Item(_ As radGridView.FilterDescriptors.ResumeNotifications, _ As (_, _)) As _
    End Class
End Namespace
