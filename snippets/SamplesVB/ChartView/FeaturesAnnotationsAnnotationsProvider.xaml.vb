Imports System.Collections.ObjectModel
Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Controls.ChartView
Imports WpfApplication.SamplesCS.ChartView.FeaturesAnnotationsAnnotationsProvider

Namespace WpfApplication.SamplesCS.ChartView
    Public Partial Class FeaturesAnnotationsAnnotationsProvider
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub



        ' >> radchartview-features-annotations-annotations-provider-example_6_defining_the_annotationcreated_event_handler-vb
        Private Sub ChartAnnotationsProvider_AnnotationCreated(sender As Object, e As ChartAnnotationCreatedEventArgs)
            Dim annotationViewModel = e.Context
            Dim annotation = New CartesianGridLineAnnotation()
            ' set up the annotation
            e.Annotation = annotation
        End Sub
        ' << radchartview-features-annotations-annotations-provider-example_6_defining_the_annotationcreated_event_handler-vb

        ' >> radchartview-features-annotations-annotations-provider-example_8_defining_the_annotation_models-vb
        Public Class GridLineAnnotationModel
            Public Property Value As Double
            Public Property Fill As Brush
        End Class

        Public Class MarkedZoneAnnotationModel
            Public Property VerticalFrom As Double
            Public Property VerticalTo As Double
            Public Property HorizontalFrom As String
            Public Property HorizontalTo As String
            Public Property Fill As Brush
        End Class
        ' << radchartview-features-annotations-annotations-provider-example_8_defining_the_annotation_models-vb

        ' >> radchartview-features-annotations-annotations-provider-example_9_defining_a_main_view_model_class-vb
        Public Class MainViewModel
            Public Property AnnotationModelsCollection As ObservableCollection(Of Object)
            Public Sub New()
                AnnotationModelsCollection = New ObservableCollection(Of Object)() From {
                        New MarkedZoneAnnotationModel() With {
        .HorizontalFrom = "February",
        .HorizontalTo = "April",
        .VerticalTo = 5,
        .VerticalFrom = 2,
        .Fill = Brushes.Green
    },
    New GridLineAnnotationModel() With {
        .Value = 6,
        .Fill = Brushes.Orange
    }
}
            End Sub
        End Class
        ' << radchartview-features-annotations-annotations-provider-example_9_defining_a_main_view_model_class-vb

    End Class


    ' >> radchartview-features-annotations-annotations-provider-example_10_creating_the_descriptor_selector-vb
    Public Class MyAnnotationsDescriptorSelector
        Inherits ChartAnnotationDescriptorSelector
        Public Property MarkedZoneAnnotationDescriptor As ChartAnnotationDescriptor
        Public Property GridLineAnnotationDescriptor As ChartAnnotationDescriptor

        Public Overrides Function SelectDescriptor(provider As ChartAnnotationsProvider, context As Object) As ChartAnnotationDescriptor
            If TypeOf context Is MarkedZoneAnnotationModel Then
                Return MarkedZoneAnnotationDescriptor
            ElseIf TypeOf context Is GridLineAnnotationModel Then
                Return GridLineAnnotationDescriptor
            End If

            Return MyBase.SelectDescriptor(provider, context)
        End Function
    End Class
    ' << radchartview-features-annotations-annotations-provider-example_10_creating_the_descriptor_selector-vb

    ' >> radchartview-features-annotations-annotations-provider-example_3_creating_chartannotationdescriptorselector-vb
    Public Class MyAnnotationDescriptorSelector
        Inherits ChartAnnotationDescriptorSelector
        Public Property MarkedZoneAnnotationDescriptor As ChartAnnotationDescriptor
        Public Property GridLineAnnotationDescriptor As ChartAnnotationDescriptor

        Public Overrides Function SelectDescriptor(provider As ChartAnnotationsProvider, context As Object) As ChartAnnotationDescriptor
            ' Here you can define logic that returns different descriptors based on a condition.
            If TypeOf context Is ModelA Then
                Return MarkedZoneAnnotationDescriptor
            ElseIf TypeOf context Is ModelB Then
                Return GridLineAnnotationDescriptor
            Else
                Return MyBase.SelectDescriptor(provider, context)
            End If
        End Function
    End Class
    ' << radchartview-features-annotations-annotations-provider-example_3_creating_chartannotationdescriptorselector-vb
End Namespace
