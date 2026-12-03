using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class PopulatingWithDataMvvmSupport : Window
    {
        public PopulatingWithDataMvvmSupport()
        {
            this.InitializeComponent();
        }

        // >> radtimeline-populating-with-data-mvvm-support-block_1-cs
        public class Product
        {
            public TimeSpan Duration { get; set; }
            public DateTime Date { get; set; }

            public static ObservableCollection<Product> GetData(int count)
            {
                var startDate = new DateTime(2010, 1, 1);
                var endDate = new DateTime(2012, 2, 1);
                Random r = new Random();
                ObservableCollection<Product> result = new ObservableCollection<Product>();

                for (DateTime i = startDate; i < endDate; i = i.AddMonths(1))
                {
                    result.Add(new Product() { Date = i, Duration = TimeSpan.FromDays(r.Next(50, 100)) });
                }

                for (int i = 0; i < 15; i++)
                {
                    result.Add(new Product()
                    {
                        Date = startDate.AddMonths(r.Next(0, 25)).AddDays(15)
                    });
                }

                return result;
            }
        }
        // << radtimeline-populating-with-data-mvvm-support-block_1-cs

        // >> radtimeline-populating-with-data-mvvm-support-block_3-cs
        public class ExampleViewModel : ViewModelBase
        {
            private ObservableCollection<Product> _data;
            public ObservableCollection<Product> Data
            {
                get
                {
                    return this._data;
                }
                set
                {
                    if (this._data != value)
                    {
                        this._data = value;
                        this.OnPropertyChanged("Data");
                    }
                }
            }

            public ExampleViewModel()
            {
                this.Data = Product.GetData(15);
            }
        }
        // << radtimeline-populating-with-data-mvvm-support-block_3-cs

    }
}