using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System;

namespace WpfApplication.SamplesCS.TreeMap
{
    public partial class HowtoHowtoBindTreemapitemsColors : Window
    {
        public HowtoHowtoBindTreemapitemsColors()
        {
            this.InitializeComponent();
        }

        // >> radtreemap-howto-howto-bind-treemapitems-colors-block_1-cs
        public class ItemInfo
        {
            public Brush Fill { get; set; }
            public string Label { get; set; }
            public double Value { get; set; }
            public ObservableCollection<ItemInfo> Children { get; set; }

            public ItemInfo()
            {

                this.Children = new ObservableCollection<ItemInfo>();
            }
        }
        // << radtreemap-howto-howto-bind-treemapitems-colors-block_1-cs

        // >> radtreemap-howto-howto-bind-treemapitems-colors-block_2-cs
        public class ViewModel
        {
            Random rnd = new Random();
            public ObservableCollection<ItemInfo> Data { get; set; }
            public ViewModel()
            {
                Data = GetData();
            }
            private ObservableCollection<ItemInfo> GetData()
            {
                var source = new ObservableCollection<ItemInfo>();
                for (int i = 0; i < 2; i++)
                {
                    var level1Item = new ItemInfo()
                    {
                        Value = rnd.Next(10, 100),
                        Label = "Level 1 Item - " + i,
                        Fill = new SolidColorBrush(Color.FromRgb((byte)rnd.Next(1, 255), (byte)rnd.Next(1, 255), (byte)rnd.Next(1, 233)))
                    };

                    for (int y = 0; y < 2; y++)
                    {
                        var level2Item = new ItemInfo()
                        {
                            Value = rnd.Next(10, 100),
                            Label = "Level 2 Item - " + y,
                            Fill = new SolidColorBrush(Color.FromRgb((byte)rnd.Next(1, 255), (byte)rnd.Next(1, 255), (byte)rnd.Next(1, 233)))
                        };

                        for (int k = 0; k < 2; k++)
                        {
                            level2Item.Children.Add(new ItemInfo()
                            {
                                Value = rnd.Next(10, 100),
                                Label = "Level 3 Item - " + k,
                                Fill = new SolidColorBrush(Color.FromRgb((byte)rnd.Next(1, 255), (byte)rnd.Next(1, 255), (byte)rnd.Next(1, 233)))
                            });
                        }
                        level1Item.Children.Add(level2Item);
                    }
                    source.Add(level1Item);
                }
                return source;
            }
        }
        // << radtreemap-howto-howto-bind-treemapitems-colors-block_2-cs

        // >> radtreemap-howto-howto-bind-treemapitems-colors-block_4-cs
        public partial class MainWindow : Window
        {
            public void SetDataContext()
            {
                this.DataContext = new ViewModel();
            }
        }
        // << radtreemap-howto-howto-bind-treemapitems-colors-block_4-cs

    }
}