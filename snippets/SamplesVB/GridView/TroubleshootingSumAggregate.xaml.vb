Imports System.Linq
Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Data

Namespace WpfApplication.SamplesCS.GridView
    Public Partial Class TroubleshootingSumAggregate
        Inherits Window
        Private playersGrid As RadGridView

        Public Class Player
            Public Property Number As Integer
        End Class

        Public Sub New()
            Me.InitializeComponent()

            ' >> radgridview-troubleshooting-sum-aggregate-solution-vb
            Dim aggregate = New AggregateFunction(Of Player, Integer)() With {
    .AggregationExpression = Function(players) Enumerable.Select(Of Player, Global.System.Int32)(players, CType(Function(x) CInt(x.Number), Func(Of Player, Integer))).Sum()
}
            playersGrid.Columns(0).AggregateFunctions.Add(aggregate)
            ' << radgridview-troubleshooting-sum-aggregate-solution-vb
        End Sub
    End Class
End Namespace
