using Telerik.Windows.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using static WpfApplication.SamplesCS.AutoCompleteBox.PopulatingWithDataBindingToObject;

namespace SamplesCS.AutoCompleteBox
{

    class MyViewModel
    {

    }

    internal class ViewModel
    {
    }

    // >> radautocompletebox-styles-and-templates-customizing-drop-down-itemtemplate-example_3_custom_datatemplateselector_class-xaml
    public class MyDropDownItemTemplateSelector : DataTemplateSelector
    {
        public DataTemplate CustomDropDownItemTemplate { get; set; }
        public DataTemplate RegularDropDownItemTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var country = item as Country;
            if (country.Name == "United States")
            {
                return RegularDropDownItemTemplate;
            }
            return CustomDropDownItemTemplate;
        }
    }
    // << radautocompletebox-styles-and-templates-customizing-drop-down-itemtemplate-example_3_custom_datatemplateselector_class-xaml
}
