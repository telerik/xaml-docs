Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.ComponentModel.DataAnnotations
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ColumnsDefiningColumns
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-columns-defining-columns-example_4_defining_a_gridviewdatacolumn_programmatically-vb
            Dim column As GridViewDataColumn = New GridViewDataColumn()
            ' << radgridview-columns-defining-columns-example_4_defining_a_gridviewdatacolumn_programmatically-vb

        End Sub

        ' >> radgridview-columns-defining-columns-example_1_defining_the_business_object-vb
        Public Class Employee
            <DisplayAttribute(AutoGenerateField:=False)>
            Public Property EmployeeId As Integer
            <DisplayAttribute(Name:="First Name")>
            Public Property FirstName As String
            <DisplayAttribute(Name:="Last Name")>
            Public Property LastName As String
        End Class
        ' << radgridview-columns-defining-columns-example_1_defining_the_business_object-vb

        ' >> radgridview-columns-defining-columns-example_2_customizing_auto_generated_columns-vb

        Private Sub gridView_AutoGeneratingColumn(sender As Object, e As GridViewAutoGeneratingColumnEventArgs)
            If Equals(TryCast(e.Column, GridViewDataColumn).DataMemberBinding.Path.Path, "Name") Then
                Dim newColumn = New GridViewDataColumn()
                newColumn.CopyPropertiesFrom(e.Column)
                newColumn.Header = "Full Name"
                newColumn.Width = 100
                e.Column = newColumn
            End If
        End Sub
        ' << radgridview-columns-defining-columns-example_2_customizing_auto_generated_columns-vb

        Private clubsGrid As RadGridView

        Public Sub DummyMethod1()
            ' >> radgridview-columns-defining-columns-example_6_defining_a_column_programmatically_with_uniquename_property_set-vb
            Dim column As GridViewDataColumn = New GridViewDataColumn()
            column.DataMemberBinding = New Binding("FirstName")
            column.Header = "My Column"
            Me.radGridView.AutoGenerateColumns = False
            Me.radGridView.Columns.Add(column)
            ' << radgridview-columns-defining-columns-example_6_defining_a_column_programmatically_with_uniquename_property_set-vb

            ' >> radgridview-columns-defining-columns-example_7_accessing_a_column_by_index-vb
            Dim myColumn = Me.radGridView.Columns("MyColumn")
            myColumn = Me.radGridView.Columns(0)
            ' << radgridview-columns-defining-columns-example_7_accessing_a_column_by_index-vb

            ' >> radgridview-columns-defining-columns-example_8_copying_the_properties_of_one_column_to_another-vb
            Dim col As GridViewDataColumn = New GridViewDataColumn()
            col.CopyPropertiesFrom(clubsGrid.Columns(0))
            clubsGrid.Columns.Add(col)
            ' << radgridview-columns-defining-columns-example_8_copying_the_properties_of_one_column_to_another-vb
        End Sub
    End Class
End Namespace
