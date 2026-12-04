Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class PopulatingWithDataBindingToADatatable
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-populating-with-data-binding-to-a-datatable-example_1_setting_up_the_viewmodel-vb
        Public Class MyViewModel
            Inherits ViewModelBase
            Private datatableField As DataTable
            Public ReadOnly Property DataTable As DataTable
                Get
                    If datatableField Is Nothing Then
                        datatableField = CreateDataTable()
                    End If

                    Return datatableField
                End Get
            End Property

            Private Function CreateDataTable() As DataTable
                Dim dataTable = New DataTable()

                dataTable.Columns.Add(New DataColumn("FirstName", GetType(String)))
                dataTable.Columns.Add(New DataColumn("LastName", GetType(String)))
                dataTable.Columns.Add(New DataColumn("City", GetType(String)))

                For i = 1 To 50
                    Dim row = dataTable.NewRow()
                    row("FirstName") = "FirstName " & i.ToString()
                    row("LastName") = "LastName" & i.ToString()
                    row("City") = "City " & i.ToString()
                    dataTable.Rows.Add(row)
                Next

                Return dataTable
            End Function
        End Class
        ' << radgridview-populating-with-data-binding-to-a-datatable-example_1_setting_up_the_viewmodel-vb
    End Class
End Namespace
