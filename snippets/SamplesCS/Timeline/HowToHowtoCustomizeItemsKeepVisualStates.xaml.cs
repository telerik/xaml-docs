using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.Timeline
{
    public partial class HowToHowtoCustomizeItemsKeepVisualStates : Window
    {
        public HowToHowtoCustomizeItemsKeepVisualStates()
        {
            this.InitializeComponent();
        }

        // >> radtimeline-how-to-howto-customize-items-keep-visual-states-block_1-cs
        public class ItemModel
        {
            public DateTime Start { get; set; }
            public TimeSpan Duration { get; set; }
            public string Title { get; set; }
        }
        // << radtimeline-how-to-howto-customize-items-keep-visual-states-block_1-cs

        // >> radtimeline-how-to-howto-customize-items-keep-visual-states-block_2-cs
        public void SetDataSource()
        {
            var startDate = new DateTime(2019, 6, 5);
            var source = new ObservableCollection<ItemModel>();
            source.Add(new ItemModel() { Title = "Item 1", Start = startDate.AddDays(3), Duration = TimeSpan.FromDays(5) });
            source.Add(new ItemModel() { Title = "Item 2", Start = startDate.AddDays(14), Duration = TimeSpan.FromDays(3) });
            source.Add(new ItemModel() { Title = "Instant Item", Start = startDate.AddDays(23) });
            this.timeline.ItemsSource = source;
        }
        // << radtimeline-how-to-howto-customize-items-keep-visual-states-block_2-cs
    }
}