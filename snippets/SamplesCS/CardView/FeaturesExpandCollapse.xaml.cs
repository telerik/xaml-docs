using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Data;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class FeaturesExpandCollapse : Window
    {
        public FeaturesExpandCollapse()
        {
            this.InitializeComponent();

            // >> radcardview-features-expand-collapse-example_1_expanding_and_collapsing_a_card-cs
            var itemsSource = (ObservableCollection<MyDataItem>)this.cardView.ItemsSource;
            var fistItem = itemsSource[0];

            this.cardView.Expand(fistItem);

            this.cardView.Collapse(fistItem);
            // << radcardview-features-expand-collapse-example_1_expanding_and_collapsing_a_card-cs

            // >> radcardview-features-expand-collapse-example_2_expanding_and_collapsing_a_group-cs
            var collectionView = (QueryableCollectionView)this.cardView.ItemsSource;
            var firstGroup = collectionView.Groups[0];

            this.cardView.Expand(firstGroup);

            this.cardView.Collapse(firstGroup);
            // << radcardview-features-expand-collapse-example_2_expanding_and_collapsing_a_group-cs

        }


    }
    internal class MyDataItem
    {
    }
}