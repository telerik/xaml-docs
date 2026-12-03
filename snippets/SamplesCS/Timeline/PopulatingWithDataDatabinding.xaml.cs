using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class PopulatingWithDataDatabinding : Window
    {

        // >> radtimeline-populating-with-data-databinding-block_1-cs
        public class Product
        {
            public IEnumerable<Item> Data { get; set; }

            public DateTime StartDate { get; set; }
            public DateTime EndDate { get; set; }
        }

        public class Item
        {
            public TimeSpan Duration { get; set; }
            public DateTime Date { get; set; }
        }
        // << radtimeline-populating-with-data-databinding-block_1-cs

        // >> radtimeline-populating-with-data-databinding-block_3-cs
        public PopulatingWithDataDatabinding() //MainWindow in WPF
        {
            InitializeComponent();

            var startDate = new DateTime(2010, 1, 1);
            var endDate = new DateTime(2012, 2, 1);

            var items = new List<Item>();
            Random r = new Random();
            for (DateTime i = startDate; i < endDate; i = i.AddMonths(1))
            {
                items.Add(new Item() { Date = i, Duration = TimeSpan.FromDays(r.Next(50, 100)) });
            }

            for (int i = 0; i < 15; i++)
            {
                items.Add(new Item()
                {
                    Date = startDate.AddMonths(r.Next(0, 25)).AddDays(15)
                });
            }

            this.DataContext = new Product() { Data = items, StartDate = startDate, EndDate = endDate, };
        }
        // << radtimeline-populating-with-data-databinding-block_3-cs

    }
}