using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.ListBox
{
    public partial class Sorting : Window
    {
        public Sorting()
        {
            this.InitializeComponent();
        }
    }

    // >> radlistbox-sorting-block_1-cs
    public class ItemInfo : ViewModelBase
    {
        private double number;

        public double Number
        {
            get { return number; }
            set { this.number = value; OnPropertyChanged("Number"); }
        }

        public string Label { get; set; }
    }
    // << radlistbox-sorting-block_1-cs

    namespace SortingBlock2NS
    {
        public class MainWindow : Window
        {
            private RadListBox listBox = new RadListBox();
            private ObservableCollection<ItemInfo> source;
            private QueryableCollectionView queryableCollectionView;

            private void InitializeComponent()
            {
            }

            // >> radlistbox-sorting-block_2-cs
            public MainWindow()
            {
                InitializeComponent();

                var r = new Random(0);
                var source = new ObservableCollection<ItemInfo>();
                for (int i = 0; i < 6; i++)
                {
                    source.Add(new ItemInfo() { Label = "Item " + i, Number = r.Next(10, 100) });
                }

                var qcv = new QueryableCollectionView(source);
                qcv.SortDescriptors.Add(new SortDescriptor() { Member = "Number", SortDirection = ListSortDirection.Descending });
                this.listBox.ItemsSource = qcv;
            }
            // << radlistbox-sorting-block_2-cs

            private void RunBlock4()
            {
                // >> radlistbox-sorting-block_4-cs
                source[0].Number = -20;
                this.queryableCollectionView.SortDescriptors.Reset();
                // << radlistbox-sorting-block_4-cs
            }
        }
    }

    namespace SortingBlock5NS
    {
        public class MainWindow : Window
        {
            private Random r = new Random(0);

            private void InitializeComponent()
            {
            }

            // >> radlistbox-sorting-block_5-cs
            public MainWindow()
            {
                InitializeComponent();
                var source = new ObservableCollection<ItemInfo>();
                for (int i = 0; i < 6; i++)
                {
                    source.Add(new ItemInfo() { Label = "Item " + i, Number = r.Next(10, 100) });
                }

                var lcv = new ListCollectionView(source);
                lcv.IsLiveSorting = true;
                lcv.SortDescriptions.Add(new SortDescription("Number", ListSortDirection.Descending));
                this.DataContext = lcv;
            }
            // << radlistbox-sorting-block_5-cs
        }
    }
}