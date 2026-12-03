using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using Telerik.Windows.Controls.Timeline;
using System;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class FeaturesCustomizingItems : Window
    {
        RadTimeline radTimeline1;
        public FeaturesCustomizingItems()
        {
            this.InitializeComponent();
            // >> radtimeline-features-customizing-items-block_2-cs
            List<Item> dataSource = new List<Item>();
            var startDate = new DateTime(2011, 1, 1);
            var endDate = new DateTime(2011, 6, 1);

            Random r = new Random();
            for (DateTime i = startDate; i < endDate; i = i.AddMonths(1))
            {
                dataSource.Add(new Item() { Date = i, Duration = TimeSpan.FromDays(r.Next(50, 100)) });
            }

            for (int i = 0; i < 15; i++)
            {
                dataSource.Add(new Item() { Date = startDate.AddMonths(r.Next(0, 5)).AddDays(15) });
            }
            this.radTimeline1.ItemsSource = dataSource;

        }
        public class Item
        {
            public TimeSpan Duration { get; set; }
            public DateTime Date { get; set; }
        }
        // << radtimeline-features-customizing-items-block_2-cs
    }
}

namespace WpfApplication.SamplesCS.Timeline3
{
    public class Product
    {
        public TimeSpan Duration { get; set; }
        public DateTime Date { get; set; }
    }

    public class ExampleViewModel : ViewModelBase
    {
        public DataTemplateSelector CustomItemTemplateSelector { get; set; }
    }




    // >> radtimeline-features-customizing-items-block_4-cs
    public class CustomItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate InstantItemTemplate { get; set; }
        public DataTemplate ItemWithDurationTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            TimelineDataItem data = item as TimelineDataItem;
            Product productItem;

            if (data == null)
                productItem = item as Product;
            else
                productItem = data.DataItem as Product;

            if (productItem == null)
                return base.SelectTemplate(item, container);

            if (productItem.Duration.Days != 0)
                return this.ItemWithDurationTemplate;
            else
                return this.InstantItemTemplate;
        }
    }
    // << radtimeline-features-customizing-items-block_4-cs
}
namespace WpfApplication.SamplesCS.Timeline2
{
    public partial class FeaturesCustomizingItems
    {
        // >> radtimeline-features-customizing-items-block_6-cs
        private DataTemplateSelector customItemTemplateSelector;
        public DataTemplateSelector CustomItemTemplateSelector
        {
            get
            {
                return this.customItemTemplateSelector;
            }
            set
            {
                this.customItemTemplateSelector = value;
            }
        }
        // << radtimeline-features-customizing-items-block_6-cs

    }
}

namespace WpfApplication.SamplesCS.Timeline3
{


}