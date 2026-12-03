using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.AutoCompleteBox
{
    public partial class FeaturesHighlightbehavior : Window
    {
        public FeaturesHighlightbehavior()
        {
            this.InitializeComponent();
        }

        // >> radautocompletebox-features-highlightbehavior-creation_of_custom_class-cs
        public class MyHighlightBehavior : HighlightBehavior
        {
        }
        // << radautocompletebox-features-highlightbehavior-creation_of_custom_class-cs


        public class MyHighlightBehavior2 : HighlightBehavior
        {
            // >> radautocompletebox-features-highlightbehavior-overriding_findhighlightedindex-cs
            public override int FindHighlightedIndex(string searchText, System.Collections.IList filteredItems, IEnumerable<object> escapedItems, string textSearchPath, TextSearchMode textSearchMode)
            {
                var items = filteredItems.OfType<Item>().ToList<Item>();
                if (items != null)
                {
                    if (items.Any(x => x.Name == searchText))
                    {
                        // there is an exact match
                        var matchedItem = items.First(x => x.Name == searchText);
                        // return the index of the matched item
                        return items.IndexOf(matchedItem);
                    }
                }
                // there isn't exact match
                // return the index of the last item from the filtered items 
                return items.Count - 1;
            }


            // << radautocompletebox-features-highlightbehavior-overriding_findhighlightedindex-cs
        }
        private class Item
        {
            public string Name { get; set; }
        }
    }
}