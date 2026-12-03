using System.Collections.Generic;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToGenericDescriptor : Window
    {
        public class Employee
        {
        }

        public FilteringHowToGenericDescriptor()
        {
            this.InitializeComponent();

            List<Employee> prospects = new List<Employee>();
            // >> radgridview-filtering-how-to-generic-descriptor-example_3_create_a_generic_filterdescriptor_t-cs
            var descriptor = new FilterDescriptor<Employee> { FilteringExpression = e => prospects.Contains(e) };
            // << radgridview-filtering-how-to-generic-descriptor-example_3_create_a_generic_filterdescriptor_t-cs
        }
    }
}