using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.PivotGrid
{
    public partial class FeaturesLocaldatasourceproviderDataAnnotations : Window
    {
        public FeaturesLocaldatasourceproviderDataAnnotations()
        {
            this.InitializeComponent();
        }

        // >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_1-cs
        public class Order
        {
            public DateTime Date { get; set; }
            public string Product { get; set; }
            public int Quantity { get; set; }
            public double Net { get; set; }
            public string Promotion { get; set; }
            public string Advertisement { get; set; }
        }
        // << radpivotgrid-features-localdatasourceprovider-data-annotations-block_1-cs

        public class OrderBlock2
        {
            // >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_2-cs
            //Rename the Date property to Month in the UI
            [Display(Name = "Month")]
            public DateTime Date { get; set; }

            //Hide Product from the UI
            [Display(AutoGenerateField = false)]
            public string Product { get; set; }
            // << radpivotgrid-features-localdatasourceprovider-data-annotations-block_2-cs
        }

        public class OrderBlock3
        {
            // >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_3-cs
            //Hide Product from the UI
            [Browsable(false)]
            public string Product { get; set; }
            // << radpivotgrid-features-localdatasourceprovider-data-annotations-block_3-cs
        }

        public class OrderBlock4
        {
            // >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_4-cs
            //Rename the Date property to Month in the UI
            [DisplayName("Month")]
            public DateTime Date { get; set; }
            // << radpivotgrid-features-localdatasourceprovider-data-annotations-block_4-cs
        }

        public class OrderBlock5
        {
            // >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_5-cs
            //Rename the Date property to Month in the UI
            [Display(Name = "Month")]
            public DateTime Date { get; set; }

            //Hide Product from the UI
            [Display(AutoGenerateField = false)]
            public string Product { get; set; }
            // << radpivotgrid-features-localdatasourceprovider-data-annotations-block_5-cs
        }

        public class OrderBlock6
        {
            // >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_6-cs
            //Hide Product from the UI
            [Browsable(false)]
            public string Product { get; set; }
            // << radpivotgrid-features-localdatasourceprovider-data-annotations-block_6-cs
        }

        // >> radpivotgrid-features-localdatasourceprovider-data-annotations-block_7-cs
        public class OrderAnnotated
        {
            //Rename the Date property to Month in the UI
            [Display(Name = "Month")]
            public DateTime Date { get; set; }

            public string Product { get; set; }

            //Hide Quantiy from the UI
            [Display(AutoGenerateField = false)]
            public int Quantity { get; set; }

            public double Net { get; set; }

            public string Promotion { get; set; }

            //Hide Product from the UI
            [Browsable(false)]
            public string Advertisement { get; set; }
        }
        // << radpivotgrid-features-localdatasourceprovider-data-annotations-block_7-cs

    }
}