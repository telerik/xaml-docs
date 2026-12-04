using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;
using Telerik.Charting;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using static WpfApplication.SamplesCS.ChartView.FeaturesAnnotationsAnnotationsProvider;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class FeaturesAnnotationsAnnotationsProvider : Window
    {
        public FeaturesAnnotationsAnnotationsProvider()
        {
            this.InitializeComponent();
        }



        // >> radchartview-features-annotations-annotations-provider-example_6_defining_the_annotationcreated_event_handler-cs
        private void ChartAnnotationsProvider_AnnotationCreated(object sender, ChartAnnotationCreatedEventArgs e)
        {
            object annotationViewModel = e.Context;
            var annotation = new CartesianGridLineAnnotation();
            // set up the annotation
            e.Annotation = annotation;
        }
        // << radchartview-features-annotations-annotations-provider-example_6_defining_the_annotationcreated_event_handler-cs

        // >> radchartview-features-annotations-annotations-provider-example_8_defining_the_annotation_models-cs
        public class GridLineAnnotationModel
        {
            public double Value { get; set; }
            public Brush Fill { get; set; }
        }

        public class MarkedZoneAnnotationModel
        {
            public double VerticalFrom { get; set; }
            public double VerticalTo { get; set; }
            public string HorizontalFrom { get; set; }
            public string HorizontalTo { get; set; }
            public Brush Fill { get; set; }
        }
        // << radchartview-features-annotations-annotations-provider-example_8_defining_the_annotation_models-cs

        // >> radchartview-features-annotations-annotations-provider-example_9_defining_a_main_view_model_class-cs
        public class MainViewModel
        {
            public ObservableCollection<object> AnnotationModelsCollection { get; set; }
            public MainViewModel()
            {
                this.AnnotationModelsCollection = new ObservableCollection<object>()
                {
                    new MarkedZoneAnnotationModel()
                    {
                        HorizontalFrom = "February",
                        HorizontalTo="April",
                        VerticalTo = 5,
                        VerticalFrom = 2,
                        Fill = Brushes.Green,
                    },
                    new GridLineAnnotationModel() { Value = 6, Fill = Brushes.Orange, },
                };
            }
        }
        // << radchartview-features-annotations-annotations-provider-example_9_defining_a_main_view_model_class-cs

    }


    // >> radchartview-features-annotations-annotations-provider-example_10_creating_the_descriptor_selector-cs
    public class MyAnnotationsDescriptorSelector : ChartAnnotationDescriptorSelector
    {
        public ChartAnnotationDescriptor MarkedZoneAnnotationDescriptor { get; set; }
        public ChartAnnotationDescriptor GridLineAnnotationDescriptor { get; set; }

        public override ChartAnnotationDescriptor SelectDescriptor(ChartAnnotationsProvider provider, object context)
        {
            if (context is MarkedZoneAnnotationModel)
            {
                return this.MarkedZoneAnnotationDescriptor;
            }
            else if (context is GridLineAnnotationModel)
            {
                return this.GridLineAnnotationDescriptor;
            }

            return base.SelectDescriptor(provider, context);
        }
    }
    // << radchartview-features-annotations-annotations-provider-example_10_creating_the_descriptor_selector-cs

    // >> radchartview-features-annotations-annotations-provider-example_3_creating_chartannotationdescriptorselector-cs
    public class MyAnnotationDescriptorSelector : ChartAnnotationDescriptorSelector
    {
        public ChartAnnotationDescriptor MarkedZoneAnnotationDescriptor { get; set; }
        public ChartAnnotationDescriptor GridLineAnnotationDescriptor { get; set; }

        public override ChartAnnotationDescriptor SelectDescriptor(ChartAnnotationsProvider provider, object context)
        {
            // Here you can define logic that returns different descriptors based on a condition.
            if (context is ModelA)
            {
                return this.MarkedZoneAnnotationDescriptor;
            }
            else if (context is ModelB)
            {
                return this.GridLineAnnotationDescriptor;
            }
            else
            {
                return base.SelectDescriptor(provider, context);
            }
        }
    }
    // << radchartview-features-annotations-annotations-provider-example_3_creating_chartannotationdescriptorselector-cs
}