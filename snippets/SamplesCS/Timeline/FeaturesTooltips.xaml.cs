using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Data;
using System;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class FeaturesTooltips : Window
    {
        public FeaturesTooltips()
        {
            this.InitializeComponent();
        }

    }
}
namespace WpfApplication.SamplesCS.Timeline
{
    // >> radtimeline-features-tooltips-block_1-cs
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
    // << radtimeline-features-tooltips-block_1-cs

    // >> radtimeline-features-tooltips-block_3-cs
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
    // << radtimeline-features-tooltips-block_3-cs

    // >> radtimeline-features-tooltips-block_6-cs
    public class DurationToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            TimeSpan durationDifference = (TimeSpan)value;
            if (durationDifference.Days == 0)
            {
                return new SolidColorBrush(Colors.Red);
            }
            if (durationDifference.Days > 70)
            {
                return new SolidColorBrush(Colors.Green);
            }
            return new SolidColorBrush(Colors.Black);
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
    // << radtimeline-features-tooltips-block_6-cs
}