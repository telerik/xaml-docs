using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.AutoSuggestBox.AppearanceCustomizeDropDownItems;

namespace WpfApplication.SamplesCS.AutoSuggestBox
{
    public partial class MyMainWindow : Window
    {


        // >> radautosuggestbox-features-commands-support-example_2_implementing_and_assigning_the_commands-cs
        public MyMainWindow()
        {
            InitializeComponent();
            this.radAutoSuggestBox.QueryButtonCommand = new DelegateCommand(OnQueryExecuted);
            this.radAutoSuggestBox.ClearButtonCommand = new DelegateCommand(OnClearExecuted);
        }

        private void OnClearExecuted(object obj)
        {
            this.radAutoSuggestBox.Text = string.Empty;
            this.radAutoSuggestBox.IsDropDownOpen = false;
        }

        private void OnQueryExecuted(object obj)
        {
            // Where List<CountrInfo> is the user defined collection with bussiness objects
            var source = (List<CountryInfo>)this.radAutoSuggestBox.ItemsSource;
            var queryResult = source.FirstOrDefault(x => x.Name.ToLowerInvariant().Contains(this.radAutoSuggestBox.Text));
            if (queryResult != null)
            {
                this.radAutoSuggestBox.Text = queryResult.Name;
            }
            this.radAutoSuggestBox.IsDropDownOpen = false;
        }
        // << radautosuggestbox-features-commands-support-example_2_implementing_and_assigning_the_commands-cs
    }
}