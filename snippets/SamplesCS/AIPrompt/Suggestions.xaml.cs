using Telerik.Windows.Controls;
using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApplication.SamplesCS.AIPrompt
{
    public partial class Suggestions : Window
    {
        public Suggestions()
        {
            this.InitializeComponent();
        }

        // >> radaiprompt-suggestions-defining_a_sample_model_and_a_view_model-cs
        public class SuggestionItem
        {
            public string SuggestionItemName { get; set; }
        }

        public class SuggestionsViewModel
        {
            public SuggestionsViewModel()
            {
                this.SuggestionItems = new ObservableCollection<SuggestionItem>()
                    {
                        new SuggestionItem(){ SuggestionItemName = "Hello" },
                        new SuggestionItem(){ SuggestionItemName = "World" },
                    };
            }

            public ObservableCollection<SuggestionItem> SuggestionItems { get; set; }
        }
        // << radaiprompt-suggestions-defining_a_sample_model_and_a_view_model-cs

    }
}