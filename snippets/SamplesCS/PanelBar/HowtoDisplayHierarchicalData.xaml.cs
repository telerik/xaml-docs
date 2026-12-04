using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WpfApplication.SamplesCS.PanelBar
{
    public partial class HowtoDisplayHierarchicalData : Window
    {
        public HowtoDisplayHierarchicalData()
        {
            this.InitializeComponent();
            // >> radpanelbar-howto-display-hierarchical-data-block_5-cs
            this.radPanelBar.ItemsSource = MyViewModel.GenerateItems();
            // << radpanelbar-howto-display-hierarchical-data-block_5-cs
        }



        public class MyViewModel
        {
            public MyViewModel()
            {
                this.RelatedItems = new ObservableCollection<object>();
            }
            public string Title { get; set; }
            public DateTime DateCreated { get; set; }
            public double Price { get; set; }
            public IList<object> RelatedItems { get; set; }
            // >> radpanelbar-howto-display-hierarchical-data-block_2-cs
            public static IList<object> GenerateItems()
            {
                var result = new ObservableCollection<object>();
                foreach (var num in Enumerable.Range(1, 5))
                {
                    var item = new MyViewModel();
                    item.DateCreated = DateTime.Today.AddDays(-num % 15);
                    item.Price = num * 100 + Convert.ToDouble(num) / 100;
                    item.Title = String.Format("Item {0}", num);
                    for (int i = 0; i < 5; i++)
                    {
                        var child = new MyViewModel();
                        child.DateCreated = DateTime.Today.AddDays(-num % 5 - i);
                        child.Price = num * 100 + Convert.ToDouble(num + i) / 100;
                        child.Title = String.Format("Item {0}.{1}", num, i);
                        item.RelatedItems.Add(child);
                    }
                    result.Add(item);
                }
                return result;
            }
            // << radpanelbar-howto-display-hierarchical-data-block_2-cs

        }


    }
    class WrapperClass
    {
        // >> radpanelbar-howto-display-hierarchical-data-block_1-cs
        public class MyViewModel
        {
            public MyViewModel()
            {
                this.RelatedItems = new ObservableCollection<object>();
            }
            public string Title { get; set; }
            public DateTime DateCreated { get; set; }
            public double Price { get; set; }
            public IList<object> RelatedItems { get; set; }
        }
        // << radpanelbar-howto-display-hierarchical-data-block_1-cs
    }
}