Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.GridView
Imports System.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class HierarchicalGridviewHowToAccessChildGridview
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-hierarchical-gridview-how-to-access-child-gridview-block_2-vb
        Private Sub employeeRadGridView_DataLoading(sender As Object, e As GridViewDataLoadingEventArgs)
            Dim dataControl = CType(sender, GridViewDataControl)
            If dataControl.ParentRow IsNot Nothing Then
                'dataControl is the child gridview
                dataControl.ShowGroupPanel = False
                Dim column As GridViewDataColumn = New GridViewDataColumn()
                column.DataMemberBinding = New Binding("EmployeeID")
                dataControl.Columns.Add(column)
                column = New GridViewDataColumn()
                column.DataMemberBinding = New Binding("FirstName")
                dataControl.Columns.Add(column)
                column = New GridViewDataColumn()
                column.DataMemberBinding = New Binding("LastName")
                dataControl.Columns.Add(column)
                column = New GridViewDataColumn()
                column.DataMemberBinding = New Binding("Title")
                dataControl.Columns.Add(column)
            End If
        End Sub
        ' << radgridview-hierarchical-gridview-how-to-access-child-gridview-block_2-vb
    End Class
End Namespace
