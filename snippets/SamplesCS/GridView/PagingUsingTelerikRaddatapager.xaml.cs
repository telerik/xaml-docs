using Telerik.Windows.Controls;
using System.Windows;
using System.Collections;
using System.Collections.Generic;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class PagingUsingTelerikRaddatapager : Window
    {
        public PagingUsingTelerikRaddatapager()
        {
            this.InitializeComponent();
            // >> radgridview-paging-using-telerik-raddatapager-block_2-cs
            IEnumerable data = new List<int>() { 1, 2, 3 };
            RadDataPager radDataPager = new RadDataPager();
            radDataPager.Source = data;
            // << radgridview-paging-using-telerik-raddatapager-block_2-cs
        }
    }
}