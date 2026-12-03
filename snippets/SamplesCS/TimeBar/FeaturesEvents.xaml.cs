using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.TimeBar;
using System;

namespace WpfApplication.SamplesCS.TimeBar
{
    public partial class FeaturesEvents : Window
    {
        RadTimeBar radTimeBar1;
        // >> radtimebar-features-events-block_1-cs
        public FeaturesEvents()
        {
            InitializeComponent();
            radTimeBar1.ItemIntervalChanged += new EventHandler<DrillEventArgs>(radTimeBar1_ItemIntervalChanged);
        }

        void radTimeBar1_ItemIntervalChanged(object sender, DrillEventArgs e)
        {
            if (radTimeBar1.CurrentItemInterval is MonthInterval)
            {
                radTimeBar1.SelectionStart = new DateTime(2012, 05, 1);
                radTimeBar1.SelectionEnd = new DateTime(2012, 07, 1);
            }
        }
        // << radtimebar-features-events-block_1-cs

    }
}