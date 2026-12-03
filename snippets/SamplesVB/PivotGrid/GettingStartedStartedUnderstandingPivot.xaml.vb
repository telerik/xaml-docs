Imports System.Windows
Imports Telerik.Pivot.Core

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class GettingStartedStartedUnderstandingPivot
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-getting-started-started-understanding-pivot-block_2-vb
            Dim dataProvider = New LocalDataSourceProvider()
            dataProvider.AggregatesLevel = 0
            dataProvider.AggregatesPosition = PivotAxis.Rows
            ' << radpivotgrid-getting-started-started-understanding-pivot-block_2-vb
        End Sub



    End Class
End Namespace
