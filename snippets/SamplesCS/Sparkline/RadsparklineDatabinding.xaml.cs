using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.Sparkline
{
    public partial class RadsparklineDatabinding : Window
    {
        public RadsparklineDatabinding()
        {
            this.InitializeComponent();
            // >> radsparkline-radsparkline-databinding-block_2-cs
            Random r = new Random();
            List<double> myData = new List<double>();
            for (int i = 0; i < 20; i++)
            {
                myData.Add(r.Next(0, 100));
            }
            myLinearSparkline.ItemsSource = myData;
            // << radsparkline-radsparkline-databinding-block_2-cs
        }



        // >> radsparkline-radsparkline-databinding-block_5-cs
        public partial class MainPage : UserControl
        {
            public void SetDataContext()
            {
                DateTime today = DateTime.Today;

                List<MyCost> data = new List<MyCost>()
                {
                    new MyCost() { Cost = 1, UnitCost = 2, MyDate=today },
                    new MyCost() { Cost = 2, UnitCost = 4, MyDate= today.AddDays(1)},
                    new MyCost() { Cost = 3, UnitCost = 6, MyDate=today.AddDays(2) },
                    new MyCost() { Cost = 4, UnitCost = 4, MyDate=today.AddDays(3)},
                    new MyCost() { Cost = 5, UnitCost = 8, MyDate=today.AddDays(4)},
                };
                this.DataContext = data;
            }
        }

        public class MyCost
        {
            public double Cost { get; set; }
            public double UnitCost { get; set; }
            public DateTime MyDate { get; set; }
        }
        // << radsparkline-radsparkline-databinding-block_5-cs

    }
}