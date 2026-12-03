using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.AutoCompleteBox
{
    public partial class FeaturesFilteringbehavior : Window
    {
        public FeaturesFilteringbehavior()
        {
            this.InitializeComponent();
        }

        // >> radautocompletebox-features-filteringbehavior-radautocompletebox_with_asyncfilteringbehavior-cs
        public class MyCustomFilteringBehavior : FilteringBehavior
        {
        }
        // << radautocompletebox-features-filteringbehavior-radautocompletebox_with_asyncfilteringbehavior-cs


    }

    // >> radautocompletebox-features-filteringbehavior-radautocompletebox_with_asyncfilteringbehavior-cs
    public class MyCustomFilteringBehavior : FilteringBehavior
    {
        public override IEnumerable<object> FindMatchingItems(string searchText, IList items, IEnumerable<object> escapedItems, string textSearchPath, TextSearchMode textSearchMode)
        {
            var result = base.FindMatchingItems(searchText, items, escapedItems, textSearchPath, textSearchMode) as IEnumerable<object>;

            if (string.IsNullOrEmpty(searchText) || !result.Any())
            {
                return ((IEnumerable<object>)items).Where(x => !escapedItems.Contains(x));
            }
            return result;
        }
    }
    // << radautocompletebox-features-filteringbehavior-radautocompletebox_with_asyncfilteringbehavior-cs
}