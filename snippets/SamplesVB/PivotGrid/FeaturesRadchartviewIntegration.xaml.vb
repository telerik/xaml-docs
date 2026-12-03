Imports System.Windows
Imports Telerik.Pivot.Core
Imports System.Windows.Data
Imports Telerik.Windows.Controls.ChartView
Imports System

Namespace WpfApplication.SamplesCS.PivotGrid
    Public Partial Class FeaturesRadchartviewIntegration
        Inherits Window
        Private DataProvider As LocalDataSourceProvider = New LocalDataSourceProvider()
        Public Sub New()
            Me.InitializeComponent()
            ' >> radpivotgrid-features-radchartview-integration-block_2-vb
            Dim chartViewModel = New PivotChartViewModel()
            chartViewModel.DataProvider = DataProvider
            DataContext = chartViewModel
            ' << radpivotgrid-features-radchartview-integration-block_2-vb
        End Sub



        ' >> radpivotgrid-features-radchartview-integration-block_5-vb
        Public Class SeriesSourceNameToSeriesLegendSettigsConverter
            Implements IValueConverter
            Public Function Convert(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.Convert
                Return New SeriesLegendSettings() With {
    .Title = value.ToString()
}
            End Function

            Public Function ConvertBack(value As Object, targetType As Type, parameter As Object, culture As CultureInfo) As Object Implements IValueConverter.ConvertBack
                Throw New NotImplementedException()
            End Function
        End Class
        ' << radpivotgrid-features-radchartview-integration-block_5-vb

    End Class
End Namespace
