Imports System
Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.ChartView
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesLabelsLabelDefinition
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
        ' >> radchartview-features-labels-label-definition-example_10_implement_the_seriescreated_event_handler-vb
        Private Sub ChartSeriesProvider_SeriesCreated(sender As Object, e As ChartSeriesCreatedEventArgs)
            Dim labelDefinition = New ChartSeriesLabelDefinition() With {
    .Binding = New PropertyNameDataPointBinding("Value"),
    .VerticalAlignment = VerticalAlignment.Top,
    .HorizontalAlignment = HorizontalAlignment.Center,
    .Margin = New Thickness(0, 0, 0, 10)
}
            e.Series.LabelDefinitions.Add(labelDefinition)
        End Sub
        ' << radchartview-features-labels-label-definition-example_10_implement_the_seriescreated_event_handler-vb
    End Class
    ' >> radchartview-features-labels-label-definition-example_7_implementing_the_attached_property-vb
    Public Module ChartUtilities
        Public ReadOnly LabelDefinitionProperty As DependencyProperty = DependencyProperty.RegisterAttached("LabelDefinition", GetType(ChartSeriesLabelDefinition), GetType(ChartUtilities), New PropertyMetadata(New ChartSeriesLabelDefinition(), AddressOf OnLabelDefinitionChanged))

        Public Function GetLabelDefinition(obj As DependencyObject) As ChartSeriesLabelDefinition
            Return obj.GetValue(LabelDefinitionProperty)
        End Function

        Public Sub SetLabelDefinition(obj As DependencyObject, value As ChartSeriesLabelDefinition)
            obj.SetValue(LabelDefinitionProperty, value)
        End Sub

        Private Sub OnLabelDefinitionChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
            Dim series = CType(d, CartesianSeries)
            series.LabelDefinitions.Clear()
            If e.NewValue IsNot Nothing Then
                Dim labelDefinition = CType(e.NewValue, ChartSeriesLabelDefinition)
                series.LabelDefinitions.Add(labelDefinition)
            End If
        End Sub
    End Module
    ' << radchartview-features-labels-label-definition-example_7_implementing_the_attached_property-vb




    Friend Class WrapClass
        Friend Class MyUserControl2
            Inherits UserControl
            ' >> radchartview-features-labels-label-definition-example_5_defining_series_model_see_example_2_for_the_plotinfo_definition-vb
            Public Class SeriesInfo
                Public Property Items As ObservableCollection(Of PlotInfo)
            End Class
            ' << radchartview-features-labels-label-definition-example_5_defining_series_model_see_example_2_for_the_plotinfo_definition-vb
            ' >> radchartview-features-labels-label-definition-example_6_populating_the_data-vb
            Private Shared r As Random = New Random()
            Public Sub New()
                Dim source = New ObservableCollection(Of SeriesInfo)()
                For s = 0 To 2
                    Dim seriesInfo = New SeriesInfo() With {
                        .Items = New ObservableCollection(Of PlotInfo)()
                    }
                    For i = 0 To 4
                        Dim dpValue = r.Next(100, 300)
                        seriesInfo.Items.Add(New PlotInfo() With {
                            .Category = "C" & i.ToString(),
                            .Value = dpValue
                        })
                    Next
                    source.Add(seriesInfo)
                Next
                DataContext = source
            End Sub
            ' << radchartview-features-labels-label-definition-example_6_populating_the_data-vb
        End Class
        ' >> radchartview-features-labels-label-definition-example_2_defining_data_point_model-vb
        Public Class PlotInfo
            Public Property Category As String
            Public Property Value As Double
            Public Property Label As String
        End Class
        ' << radchartview-features-labels-label-definition-example_2_defining_data_point_model-vb
        Friend Class MyUserControl
            Inherits UserControl
            ' >> radchartview-features-labels-label-definition-example_3_populating_with_data-vb
            Public Sub New()
                Dim source = New ObservableCollection(Of PlotInfo)()
                source.Add(New PlotInfo() With {
                    .Category = "A",
                    .Value = 10,
                    .Label = "Second Label A"
                })
                source.Add(New PlotInfo() With {
                    .Category = "B",
                    .Value = 5,
                    .Label = "Second Label B"
                })
                source.Add(New PlotInfo() With {
                    .Category = "C",
                    .Value = 14,
                    .Label = "Second Label C"
                })
                DataContext = source
            End Sub
            ' << radchartview-features-labels-label-definition-example_3_populating_with_data-vb
        End Class
    End Class
End Namespace
