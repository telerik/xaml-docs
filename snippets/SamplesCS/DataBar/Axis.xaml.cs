using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.DataBar
{
    public partial class Axis : Window
    {
        public Axis()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.DataBar.AxisSample
{
    using Telerik.Windows.Controls;
    using System.Collections.Generic;

    public class MyUserControl
    {
        private RadStackedDataBar stackedDataBar = new RadStackedDataBar();

        private void InitializeComponent()
        {
        }

        // >> raddatabar-axis-example_2_setting_the_radstackeddatabar_itemssource-cs
        public MyUserControl()
        {
            InitializeComponent();
            this.stackedDataBar.ItemsSource = new List<double>() { -20, 16, 20, 12, 32 };
        }
        // << raddatabar-axis-example_2_setting_the_radstackeddatabar_itemssource-cs
    }
}