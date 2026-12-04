Imports Telerik.Windows.Controls
Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class ExportHowToExportCustomColumn
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Public Class CustomGridViewDataColumn
            Inherits GridViewDataColumn
            ' >> radgridview-export-how-to-export-custom-column-block_1-vb
            Protected Overrides Function GetCellContent(item As Object) As Object
                Dim columnProperty = item.GetType().GetProperty(DataMemberBinding.Path.Path)
                Return String.Format("@ {0} @", TryCast(columnProperty.GetValue(item, Nothing), String))
            End Function
            ' << radgridview-export-how-to-export-custom-column-block_1-vb

            ' >> radgridview-export-how-to-export-custom-column-block_2-vb
            Protected Overrides Function GetExportCellContent(item As Object) As Object
                Dim columnProperty = item.GetType().GetProperty(DataMemberBinding.Path.Path)
                Return String.Format("@ {0} @", TryCast(columnProperty.GetValue(item, Nothing), String))
            End Function
            ' << radgridview-export-how-to-export-custom-column-block_2-vb
        End Class
    End Class
End Namespace
