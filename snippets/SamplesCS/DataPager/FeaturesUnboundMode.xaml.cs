using Telerik.Windows.Controls;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.DataPager
{
    public partial class FeaturesUnboundMode : Window
    {
        public FeaturesUnboundMode()
        {
            this.InitializeComponent();
        }

        private void radDataPager_PageIndexChanged(object sender, PageIndexChangedEventArgs e)
        {
        }

        public partial class UnboundModeSample
        {
            private static void InitializeComponent() { }
            private RadDataPager radDataPager;
            private RadListBox listBox;
        }

        // >> raddatapager-features-unbound-mode-block_2-cs

        public partial class UnboundModeSample : UserControl
        {
            private List<int> data;
            public UnboundModeSample()
            {
                InitializeComponent();
                this.data = Enumerable.Range(0, 100).ToList();
                this.radDataPager.ItemCount = data.Count;
                this.listBox.ItemsSource = this.data.Take(this.radDataPager.PageSize).ToList();
            }
            private void radDataPager_PageIndexChanged(object sender, PageIndexChangedEventArgs e)
            {
                if (this.data != null)
                {
                    this.listBox.ItemsSource = this.data.Skip(e.NewPageIndex * this.radDataPager.PageSize).Take(this.radDataPager.PageSize).ToList();
                }
            }
        }
        // << raddatapager-features-unbound-mode-block_2-cs
    }
}