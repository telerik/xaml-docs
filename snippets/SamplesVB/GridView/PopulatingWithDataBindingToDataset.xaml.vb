Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PopulatingWithDataBindingToDataset
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-populating-with-data-binding-to-dataset-example_1_setting_up_the_viewmodel-vb
        Public Class MainViewModel
            Inherits ViewModelBase
            Private dataSetField As DataSet
            Public ReadOnly Property DataSet As DataSet
                Get
                    If dataSetField Is Nothing Then
                        dataSetField = CreateDataSet()
                    End If

                    Return dataSetField
                End Get
            End Property

            Private Function CreateDataSet() As DataSet
                Dim dataSet As DataSet = New DataSet()
                Dim parentTable = New DataTable("Managers")
                dataSet.Tables.Add(parentTable)

                parentTable.Columns.Add(New DataColumn("Id", GetType(Integer)))
                parentTable.Columns.Add(New DataColumn("FirstName", GetType(String)))
                parentTable.Columns.Add(New DataColumn("LastName", GetType(String)))
                parentTable.Columns.Add(New DataColumn("City", GetType(String)))
                parentTable.PrimaryKey = New DataColumn() {parentTable.Columns("Id")}

                For i = 1 To 50
                    Dim row = parentTable.NewRow()
                    row("Id") = i
                    row("FirstName") = "FirstName " & i.ToString()
                    row("LastName") = "LastName" & i.ToString()
                    row("City") = "City " & i.ToString()
                    parentTable.Rows.Add(row)
                Next

                Dim childTable = New DataTable("Employees")
                dataSet.Tables.Add(childTable)

                childTable.Columns.Add(New DataColumn("Id", GetType(Integer)))
                childTable.Columns.Add(New DataColumn("ManagerId", GetType(Integer)))
                childTable.Columns.Add(New DataColumn("FirstName", GetType(String)))
                childTable.Columns.Add(New DataColumn("LastName", GetType(String)))
                childTable.Columns.Add(New DataColumn("City", GetType(String)))
                childTable.PrimaryKey = New DataColumn() {childTable.Columns("Id")}

                Dim fkColumn = childTable.Columns("ManagerId")
                Dim pkColumn = parentTable.Columns("Id")

                ' required to enable hierarchy
                parentTable.ChildRelations.Add(New DataRelation("ParentChildRelation", pkColumn, fkColumn))

                For i = 1 To 500
                    Dim row = childTable.NewRow()
                    row("Id") = i + 50
                    row("ManagerId") = i Mod 50 + 1
                    row("FirstName") = "FirstName " & i.ToString()
                    row("LastName") = "LastName" & i.ToString()
                    row("City") = "City " & i.ToString()
                    childTable.Rows.Add(row)
                Next

                Return dataSet
            End Function
        End Class
        ' << radgridview-populating-with-data-binding-to-dataset-example_1_setting_up_the_viewmodel-vb
    End Class
End Namespace
