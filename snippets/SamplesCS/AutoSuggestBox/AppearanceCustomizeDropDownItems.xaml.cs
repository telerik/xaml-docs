using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.AutoSuggestBox.AppearanceCustomizeDropDownItems;

namespace WpfApplication.SamplesCS.AutoSuggestBox
{
    public partial class AppearanceCustomizeDropDownItems : Window
    {
        public AppearanceCustomizeDropDownItems()
        {
            this.InitializeComponent();
        }



        // >> radautosuggestbox-appearance-customize-drop-down-items-example_4_creating_data_model_for_the_items-cs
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
        }

        public class CountryInfo
        {
            public string Name { get; set; }
        }
        // << radautosuggestbox-appearance-customize-drop-down-items-example_4_creating_data_model_for_the_items-cs


    }

    // >> radautosuggestbox-appearance-customize-drop-down-items-example_2_implementing_the_template_selector-cs
    public class AutoSuggestBoxItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate DefaultTemplate { get; set; }
        public DataTemplate AlternateTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var dataItem = (CountryInfo)item;
            if (dataItem.Name.Equals("Bulgaria"))
            {
                return this.AlternateTemplate;
            }
            return this.DefaultTemplate;
        }
    }
    // << radautosuggestbox-appearance-customize-drop-down-items-example_2_implementing_the_template_selector-cs
}