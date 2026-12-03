using Telerik.Windows.Controls;
using Telerik.Windows.Controls.ChartView;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ChartView3D
{
    public partial class PopulatingDataDataBinding : Window
    {
        BarSeries3D chartSeries3D;
        public PopulatingDataDataBinding()
        {
            this.InitializeComponent();
            // >> radchartview3d-populating-data-data-binding-example_1_using_propertynamedatapointbinding-cs
            chartSeries3D.XValueBinding = new PropertyNameDataPointBinding("MyXValue");
            // << radchartview3d-populating-data-data-binding-example_1_using_propertynamedatapointbinding-cs

            // >> radchartview3d-populating-data-data-binding-example_3_using_genericdatapointbinding-cs
            chartSeries3D.XValueBinding = new GenericDataPointBinding<MyBusinessObject, double>()
            {
                //ValueSelector = x => x.MyXValue
            };
            // << radchartview3d-populating-data-data-binding-example_3_using_genericdatapointbinding-cs

            // >> radchartview3d-populating-data-data-binding-step_3_create_a_new_collection_and_assing_it_to_the_datacontext_of_the_chart-cs
            var source = new ObservableCollection<MyBusinessObject>();
            source.Add(new MyBusinessObject() { XValue = 1, YValue = "C1", ZValue = 33 });
            source.Add(new MyBusinessObject() { XValue = 2.23, YValue = "C2", ZValue = 44 });
            source.Add(new MyBusinessObject() { XValue = 3, YValue = "C3", ZValue = 40 });
            source.Add(new MyBusinessObject() { XValue = 4, YValue = "C4", ZValue = 33 });
            source.Add(new MyBusinessObject() { XValue = 4.5, YValue = "C2", ZValue = 23 });

            chart.DataContext = source;
            // << radchartview3d-populating-data-data-binding-step_3_create_a_new_collection_and_assing_it_to_the_datacontext_of_the_chart-cs
        }



        // >> radchartview3d-populating-data-data-binding-step_1_create_the_business_object_for_the_data_point-cs
        public class MyBusinessObject
        {
            public double XValue { get; set; }
            public string YValue { get; set; }
            public double ZValue { get; set; }
        }
        // << radchartview3d-populating-data-data-binding-step_1_create_the_business_object_for_the_data_point-cs


    }
}