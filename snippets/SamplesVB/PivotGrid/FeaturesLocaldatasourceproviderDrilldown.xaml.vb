Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Windows.Input
Imports Telerik.Windows.Controls.Pivot
Imports Telerik.Pivot.Core
Imports Telerik.Pivot.Core.DrillDown
Imports System
Imports System.Linq

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesLocaldatasourceproviderDrilldown
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radpivotgrid-features-localdatasourceprovider-drilldown-block_1-vb
        Private Sub pivotGrid_MouseDoubleClick(sender As Object, e As MouseButtonEventArgs)
            Dim pivotGrid = TryCast(sender, RadPivotGrid)
            If pivotGrid IsNot Nothing Then
                Dim cellData = TryCast(TryCast(e.OriginalSource, FrameworkElement).DataContext, CellData)
                If cellData IsNot Nothing Then
                    Dim cellAggregateValue = TryCast(cellData.Data, CellAggregateValue)
                    Dim localProvider = TryCast(pivotGrid.DataProvider, LocalDataSourceProvider)
                    If localProvider IsNot Nothing Then
                        localProvider.GetUnderlyingData(cellAggregateValue.RowGroup, cellAggregateValue.ColumnGroup)
                    End If
                End If
            End If
        End Sub
        ' << radpivotgrid-features-localdatasourceprovider-drilldown-block_1-vb
        Private underlyingDataGridView As RadGridView
        Private errorText As String
        ' >> radpivotgrid-features-localdatasourceprovider-drilldown-block_2-vb
        Private Sub dataProvider_GetUnderlyingDataCompleted(sender As Object, e As DrillDownCompletedEventArgs)
            Dispatcher.BeginInvoke(New Action(Sub()
                                                  If e.InnerExceptions.Count() = 0 Then
                                                      underlyingDataGridView.ItemsSource = e.Result
                                                  Else
                                                      errorText = Enumerable.First(e.InnerExceptions).Message
                                                  End If
                                              End Sub))
        End Sub
        ' << radpivotgrid-features-localdatasourceprovider-drilldown-block_2-vb

    End Class
End Namespace
