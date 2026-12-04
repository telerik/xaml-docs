Imports System.Windows

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class GroupingBasics
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radgridview-grouping-basics-disable_grouping_for_a_specific_column-vb
            Me.radGridView.Columns("Title").IsGroupable = False
            ' << radgridview-grouping-basics-disable_grouping_for_a_specific_column-vb
        End Sub
    End Class
End Namespace
