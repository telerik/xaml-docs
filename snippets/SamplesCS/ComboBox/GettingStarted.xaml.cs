using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radcombobox-getting-started-example_4_simple_business_class-cs
        public class Car
        {
            public string Make { get; set; }
            public string Model { get; set; }

            public Car(string make, string model)
            {
                this.Make = make;
                this.Model = model;
            }
        }
        // << radcombobox-getting-started-example_4_simple_business_class-cs

        // >> radcombobox-getting-started-example_5_view_model_containing_observablecollection_of_sample_data-cs
        public class MyViewModel
        {
            private ObservableCollection<Car> cars;

            public ObservableCollection<Car> Cars
            {
                get
                {
                    if (this.cars == null)
                    {
                        this.cars = this.CreateCars();
                    }
                    return this.cars;
                }
            }

            private ObservableCollection<Car> CreateCars()
            {
                ObservableCollection<Car> cars = new ObservableCollection<Car>()
                   {
                       new Car("Opel", "Vectra"),
                       new Car("Ford", "Focus"),
                       new Car("Fiat", "Bravo")
                   };
                return cars;
            }
        }
        // << radcombobox-getting-started-example_5_view_model_containing_observablecollection_of_sample_data-cs
    }

    public class MyViewModel
    {
        public ObservableCollection<object> Cars { get; set; } = new ObservableCollection<object>();
    }
}