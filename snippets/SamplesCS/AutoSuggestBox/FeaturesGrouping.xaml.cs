using Telerik.Windows.Controls;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using Telerik.Windows.Controls.AutoSuggestBox;

namespace WpfApplication.SamplesCS.AutoSuggestBox.FeaturesGrouping
{
    public partial class MainWindow : Window
    {


        // >> radautosuggestbox-features-grouping-example_2_create_model_for_the_items-cs
        public class SuggestionInfo
        {
            public string Name { get; set; }
            public string GroupKey { get; set; }
        }
        // << radautosuggestbox-features-grouping-example_2_create_model_for_the_items-cs

        // >> radautosuggestbox-features-grouping-example_3_populate_the_itemssource_with_icollectionview_object_and_prepare_a_filter-cs
        public MainWindow()
        {
            InitializeComponent();

            var source = new ObservableCollection<SuggestionInfo>();
            for (int i = 0; i < 3; i++)
            {
                string currentGroup = "G" + i;
                for (int k = 0; k < 4; k++)
                {
                    source.Add(new SuggestionInfo() { Name = "Item " + k, GroupKey = currentGroup });
                }
            }

            var collectionView = CollectionViewSource.GetDefaultView(source);
            collectionView.GroupDescriptions.Add(new PropertyGroupDescription("GroupKey"));
            collectionView.Filter = new Predicate<object>(FilterItem);
            this.radAutoSuggestBox.ItemsSource = collectionView;
        }

        public bool FilterItem(object value)
        {
            return ((SuggestionInfo)value).Name.ToLowerInvariant().Contains(this.radAutoSuggestBox.Text.ToLowerInvariant());
        }
        // << radautosuggestbox-features-grouping-example_3_populate_the_itemssource_with_icollectionview_object_and_prepare_a_filter-cs

        // >> radautosuggestbox-features-grouping-example_4_trigger_the_icollectionview_filtering_on_textchanged-cs
        private void RadAutoSuggestBox_TextChanged(object sender, Telerik.Windows.Controls.AutoSuggestBox.TextChangedEventArgs e)
        {
            if (e.Reason == TextChangeReason.UserInput)
            {
                var collectionView = (ICollectionView)this.radAutoSuggestBox.ItemsSource;
                collectionView.Refresh();
            }
        }
        // << radautosuggestbox-features-grouping-example_4_trigger_the_icollectionview_filtering_on_textchanged-cs
    }
}