using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.DataBar
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }
    }
}

namespace WpfApplication.SamplesCS.DataBar.GettingStartedSample
{
    using Telerik.Windows.Controls;
    using System.Collections.Generic;

    public class MyUserControl
    {
        private RadStackedDataBar stackedDataBar = new RadStackedDataBar();

        private void InitializeComponent()
        {
        }

        // >> raddatabar-getting-started-example_3_setting_radstackeddatabar_itemssource-cs
        public MyUserControl()
        {
            InitializeComponent();
            this.stackedDataBar.ItemsSource = new List<double>() { 16, 20, 12, 32 };
        }
        // << raddatabar-getting-started-example_3_setting_radstackeddatabar_itemssource-cs
    }
}