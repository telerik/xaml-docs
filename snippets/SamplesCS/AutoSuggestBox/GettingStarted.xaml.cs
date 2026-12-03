using Telerik.Windows.Controls;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls.AutoSuggestBox;

namespace WpfApplication.SamplesCS.AutoSuggestBox
{
    public partial class GettingStarted : Window
    {
        // >> radautosuggestbox-appearance-customize-drop-down-items-example_5_populating_the_control_with_data-cs
        public GettingStarted()
        {
            InitializeComponent();
            this.radAutoSuggestBox.ItemsSource = CountryDataProvider.Countries;
        }
        // << radautosuggestbox-appearance-customize-drop-down-items-example_5_populating_the_control_with_data-cs


        // >> radautosuggestbox-getting-started-example_1_creating_sample_data_provider-cs
        public static class CountryDataProvider
        {
            public static List<CountryInfo> Countries { get; set; }

            static CountryDataProvider()
            {
                Countries = new List<CountryInfo>();
                var cultures = CultureInfo.GetCultures(CultureTypes.SpecificCultures);
                foreach (CultureInfo culture in cultures)
                {
                    var regionInfo = new RegionInfo(culture.LCID);
                    if (!Countries.Any(x => x.Name.Equals(regionInfo.EnglishName)))
                    {
                        Countries.Add(new CountryInfo() { Name = regionInfo.EnglishName });
                    }
                }
            }

            public static List<CountryInfo> GetCountriesByText(string searchText)
            {
                var result = new List<CountryInfo>();
                var lowerText = searchText.ToLowerInvariant();
                return Countries.Where(x => x.Name.ToLowerInvariant().Contains(lowerText)).ToList();
            }
        }

        public class CountryInfo
        {
            public string Name { get; set; }
        }
        // << radautosuggestbox-getting-started-example_1_creating_sample_data_provider-cs

        // >> radautosuggestbox-getting-started-example_3_implementing_filtering_in_the_textchanged_event_handler-cs
        private void RadAutoSuggestBox_TextChanged(object sender, Telerik.Windows.Controls.AutoSuggestBox.TextChangedEventArgs e)
        {
            if (e.Reason == TextChangeReason.UserInput)
            {
                this.radAutoSuggestBox.ItemsSource = CountryDataProvider.GetCountriesByText(this.radAutoSuggestBox.Text);
            }
        }
        // << radautosuggestbox-getting-started-example_3_implementing_filtering_in_the_textchanged_event_handler-cs
    }
}