using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class FeaturesFilteringWindow : Window
    {
        // >> radcardview-features-filtering-example_3_setting_the_datacontext-cs
        public FeaturesFilteringWindow()
        {
            this.InitializeComponent();
            this.DataContext = new MainViewModel();
        }
        // << radcardview-features-filtering-example_3_setting_the_datacontext-cs

        // >> radcardview-features-filtering-example_2_defining_the_model-cs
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
                CollectionView.FilterDescriptors.Add(new FilterDescriptor()
                {
                    Member = "Name",
                    Operator = FilterOperator.Contains,
                    Value = "1"
                });
            }
        }
        // << radcardview-features-filtering-example_2_defining_the_model-cs


    }
}