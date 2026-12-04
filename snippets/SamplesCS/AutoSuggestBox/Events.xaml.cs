using System;
using System.Collections;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.AutoSuggestBox;

namespace WpfApplication.SamplesCS.AutoSuggestBox
{
    public partial class Events : Window
    {
        RadAutoCompleteBox radAutoSuggestBox = new RadAutoCompleteBox();
        public Events()
        {
            this.InitializeComponent();
        }

        // >> radautosuggestbox-events-block_1-cs
        private void RadAutoSuggestBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (e.Reason == TextChangeReason.UserInput)
            {
                this.radAutoSuggestBox.ItemsSource = MyGetFilteredItems(this.radAutoSuggestBox.SearchText);
            }
        }
        // << radautosuggestbox-events-block_1-cs

        private IEnumerable MyGetFilteredItems(object text)
        {
            throw new NotImplementedException();
        }

        // >> radautosuggestbox-events-block_2-cs
        private void RadAutoSuggestBox_QuerySubmitted(object sender, QuerySubmittedEventArgs e)
        {
        }
        // << radautosuggestbox-events-block_2-cs

        // >> radautosuggestbox-events-block_3-cs
        private void RadAutoSuggestBox_SuggestionChosen(object sender, SuggestionChosenEventArgs e)
        {
        }
        // << radautosuggestbox-events-block_3-cs
    }
}