using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.DataBar
{
    public partial class Databinding : Window
    {
        public Databinding()
        {
            this.InitializeComponent();
        }

        // >> raddatabar-databinding-example_1_creating_a_sample_model_containing_information_about_the_data_bars-cs
        public class Product
        {
            public int Value1 { get; set; }
            public int Value2 { get; set; }

            public IEnumerable<int> Ints { get; set; }
            public IEnumerable<Item> Items { get; set; }
        }

        public class Item
        {
            public double Val { get; set; }
            public string Name { get; set; }
        }
        // << raddatabar-databinding-example_1_creating_a_sample_model_containing_information_about_the_data_bars-cs

        private void SetUpModel()
        {
            // >> raddatabar-databinding-example_2_setting_up_the_model-cs
            var items = new List<Item>()
            {
                new Item{ Val = 9, Name = "nine", },
                new Item{ Val = 10, Name = "ten", },
                new Item{ Val = 11, Name = "eleven", },
                new Item{ Val = 20, Name = "twenty", },
                new Item{ Val = 22, Name = "twenty two", },
                new Item{ Val = 90, Name = "ninety", },

                new Item{ Val = -9, Name = "-nine", },
                new Item{ Val = -10, Name = "-ten", },
                new Item{ Val = -11, Name = "-eleven", },
                new Item{ Val = -20, Name = "-twenty", },
                new Item{ Val = -100, Name = "-hundred", },
            };

            this.DataContext = new Product() { Value1 = 20, Value2 = 30, Ints = new List<int>() { 5, 6, 7, 8, 9, }, Items = items };
            // << raddatabar-databinding-example_2_setting_up_the_model-cs
        }
    }
}