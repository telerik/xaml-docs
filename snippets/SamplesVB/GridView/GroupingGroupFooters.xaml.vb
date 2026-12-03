Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GroupingGroupFooters
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radgridview-grouping-group-footers-block_3-vb
        Private Sub EnableGroupFooters()
            Me.radGridView.ShowGroupFooters = True
        End Sub
        ' << radgridview-grouping-group-footers-block_3-vb
    End Class
End Namespace
