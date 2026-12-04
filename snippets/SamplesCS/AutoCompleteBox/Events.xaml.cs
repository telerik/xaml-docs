using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.AutoCompleteBox
{
    public partial class Events : Window
    {

        RadAutoCompleteBox autoCompleteBox = new RadAutoCompleteBox();

        // >> radautocompletebox-events-example_1_modify_the_collection_with_the_found_results_from_the_event_arguments-cs
        public Events()
        {
            InitializeComponent();

            var source = new List<ItemInfo>();
            for (int i = 0; i < 100000; i++)
            {
                source.Add(new ItemInfo() { Id = i });
            }
            this.autoCompleteBox.ItemsSource = source;
            var behavior = new AsyncFilteringBehavior();
            behavior.ItemsFound += Behavior_ItemsFound;
            this.autoCompleteBox.FilteringBehavior = behavior;
        }

        private void Behavior_ItemsFound(object sender, Telerik.Windows.Controls.Primitives.AsyncItemSearchEventArgs e)
        {
            var result = (List<object>)e.Result;
            var orderedResult = result.OfType<ItemInfo>().OrderByDescending(x => x.Id).ToList();
            result.Clear();
            foreach (var item in orderedResult)
            {
                result.Add(item);
            }
        }
        // << radautocompletebox-events-example_1_modify_the_collection_with_the_found_results_from_the_event_arguments-cs

        private class ItemInfo
        {
            public int Id { get; internal set; }
        }
    }
}