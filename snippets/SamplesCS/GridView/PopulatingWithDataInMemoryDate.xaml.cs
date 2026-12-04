using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class PopulatingWithDataInMemoryDate : Window
    {
        public PopulatingWithDataInMemoryDate()
        {
            this.InitializeComponent();
        }
    }

    // >> radgridview-populating-with-data-in-memory-date-block_1-cs
    public class Car
    {
        public Car()
        {
        }

        public Car(string name, string description)
        {
            this.Name = name;
            this.Description = description;
        }

        public string Name { get; set; }

        public string Description { get; set; }
    }
    // << radgridview-populating-with-data-in-memory-date-block_1-cs

    // >> radgridview-populating-with-data-in-memory-date-block_2-cs
    public class RadGridViewSampleData
    {
        public RadGridViewSampleData()
        {
            Cars = new ObservableCollection<Car>();
            Cars.Add(new Car("BMW", "A german luxury car."));
            Cars.Add(new Car("Porsche", "A german sports car."));
            Cars.Add(new Car("Citroen", "A french luxury car."));
            Cars.Add(new Car("Renault", "A french family car."));
        }

        public ObservableCollection<Car> Cars { get; set; }
    }
    // << radgridview-populating-with-data-in-memory-date-block_2-cs
}