using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.TreeMap
{
    public partial class PopulatingWithDataRadpivotmap : Window
    {
        public PopulatingWithDataRadpivotmap()
        {
            this.InitializeComponent();
        }

        // >> radtreemap-populating-with-data-radpivotmap-block_1-cs
        public class TestData
        {
            public int Value { get; set; }
            public string Category { get; set; }
            public string Subcategory { get; set; }
        }
        // << radtreemap-populating-with-data-radpivotmap-block_1-cs

        public class MainWindow : Window
        {
            private void InitializeComponent() { }

            // >> radtreemap-populating-with-data-radpivotmap-block_3-cs
            public MainWindow()
            {
                InitializeComponent();
                this.DataContext = new List<TestData>()
                {
                    new TestData { Category = "A", Subcategory = "100", Value = 10 },
                    new TestData { Category = "B", Subcategory = "100", Value = 25 },
                    new TestData { Category = "C", Subcategory = "200", Value = 40 },
                    new TestData { Category = "D", Subcategory = "200", Value = 15 },
                    new TestData { Category = "E", Subcategory = "200", Value = 30 },
                };
            }
            // << radtreemap-populating-with-data-radpivotmap-block_3-cs
        }

    }
}