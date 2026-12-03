using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;
using System.Collections.Specialized;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.DataFilter
{
    public partial class FeaturesUnboundMode : Window
    {
        public FeaturesUnboundMode()
        {
            this.InitializeComponent();
        }
    }

}

namespace WpfApplication.SamplesCS.DataFilter.FeaturesUnboundModeSample
{
    using Telerik.Windows.Controls;
    using System.Linq;
    using System.Collections.Specialized;
    using System.Collections.ObjectModel;
    using Telerik.Windows.Controls.Data.DataFilter;
    using Telerik.Windows.Data;

    public class UnboundModeSample
    {
        private RadDataFilter radDataFilter = new RadDataFilter();
        private RadGridView radGridView = new RadGridView();

        private void InitializeComponent()
        {
        }

        // >> raddatafilter-features-unbound-mode-block_2-cs

        public UnboundModeSample()
        {
            InitializeComponent();
            ItemPropertyDefinition nameDefinition = new ItemPropertyDefinition("Name", typeof(string), "Employee's Name");
            this.radDataFilter.ItemPropertyDefinitions.Add(nameDefinition);
            this.radDataFilter.FilterDescriptors.CollectionChanged += this.FilterDescriptors_CollectionChanged;
            this.radGridView.ItemsSource = RadGridViewSampleData.GetEmployees();
        }
        private void FilterDescriptors_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add)
            {
                this.radGridView.FilterDescriptors.AddRange(e.NewItems.OfType<IFilterDescriptor>());
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove)
            {
                foreach (var item in e.OldItems.OfType<IFilterDescriptor>())
                {
                    this.radGridView.FilterDescriptors.Remove(item);
                }
            }
        }
        // << raddatafilter-features-unbound-mode-block_2-cs
    }

    // >> raddatafilter-features-unbound-mode-block_3-cs

    public class Employee
    {
        public Employee(string name, string companyName, string title)
        {
            this.Name = name;
            this.CompanyName = companyName;
            this.Title = title;
        }
        public string Name
        {
            get;
            set;
        }
        public string CompanyName
        {
            get;
            set;
        }
        public string Title
        {
            get;
            set;
        }
    }
    // << raddatafilter-features-unbound-mode-block_3-cs

    public static class RadGridViewSampleData
    {
        public static ObservableCollection<Employee> GetEmployees()
        {
            return new ObservableCollection<Employee>();
        }
    }
}
