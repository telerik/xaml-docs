using System;
using Telerik.Charting;
using System.Windows;
using System.Collections.Generic;
using System.ComponentModel;
using Telerik.Windows.Controls;
using System.Drawing;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.ChartView
{
    public partial class PopulatingWithDataBindingTheColorOfSeriesItems : Window
    {
        public PopulatingWithDataBindingTheColorOfSeriesItems()
        {
            this.InitializeComponent();
        }

        // >> radchartview-populating-with-data-binding-the-color-of-series-items-example_1_defining_the_data_model-cs
        public class ChartData : INotifyPropertyChanged
        {
            private int _category;
            public int Category
            {
                get { return this._category; }
                set { this._category = value; this.OnPropertyChanged("Category"); }
            }

            private double _value;
            public double Value
            {
                get { return this._value; }
                set { this._value = value; this.OnPropertyChanged("Value"); }
            }

            private System.Windows.Media.Brush _color;
            public System.Windows.Media.Brush Color
            {
                get { return this._color; }
                set { this._color = value; this.OnPropertyChanged("Color"); }
            }

            public event PropertyChangedEventHandler PropertyChanged;
            private void OnPropertyChanged(string propertyName)
            {
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }
        // << radchartview-populating-with-data-binding-the-color-of-series-items-example_1_defining_the_data_model-cs

        // >> radchartview-populating-with-data-binding-the-color-of-series-items-example_2_populating_the_data_collection-cs
        public void PopulateData()
        {
            DataContext = GetData(12);
        }

        public static List<ChartData> GetData(int dataSize)
        {
            Random rnd = new Random();
            var result = new List<ChartData>();

            for (int i = 0; i < dataSize; i++)
            {
                result.Add(new ChartData()
                {
                    Category = i,
                    Value = rnd.Next(1, 100),
                    Color = new SolidColorBrush(
                        System.Windows.Media.Color.FromArgb(255, (byte)rnd.Next(0, 256), (byte)rnd.Next(0, 256), (byte)rnd.Next(0, 256)))
                });
            }

            return result;
        }
        // << radchartview-populating-with-data-binding-the-color-of-series-items-example_2_populating_the_data_collection-cs
    }
}