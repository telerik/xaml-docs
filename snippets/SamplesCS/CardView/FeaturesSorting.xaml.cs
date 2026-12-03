using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class FeaturesSortingWindow : Window
    {
        // >> radcardview-features-sorting-example_3_setting_the_datacontext-cs
        public FeaturesSortingWindow()
        {
            InitializeComponent();
            this.DataContext = new MainViewModel();
        }
        // << radcardview-features-sorting-example_3_setting_the_datacontext-cs


        // >> radcardview-features-sorting-example_2_defining_the_model-cs
        public class CardInfo
        {
            public string Header { get; set; }
            public string Name { get; set; }
            public int Number { get; set; }
            public string Category { get; set; }
        }

        public class MainViewModel
        {
            public ObservableCollection<CardInfo> Items { get; private set; }
            public QueryableCollectionView CollectionView { get; private set; }

            public MainViewModel()
            {
                int counter = 0;
                Items = new ObservableCollection<CardInfo>();
                for (int g = 0; g < 3; g++)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        Items.Add(new CardInfo()
                        {
                            Header = "Card " + counter,
                            Name = "Name " + counter,
                            Number = counter,
                            Category = "Category " + g
                        });
                        counter++;
                    }
                }

                CollectionView = new QueryableCollectionView(Items);
                CollectionView.SortDescriptors.Add(new SortDescriptor() { Member = "Name", SortDirection = ListSortDirection.Descending });
            }
        }
        // << radcardview-features-sorting-example_2_defining_the_model-cs


    }
}