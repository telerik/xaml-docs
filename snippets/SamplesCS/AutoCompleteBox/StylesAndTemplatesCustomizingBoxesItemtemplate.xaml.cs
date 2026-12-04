using Telerik.Windows.Controls;
using System;
using System.Windows;

namespace WpfApplication.SamplesCS.AutoCompleteBox
{
    public partial class StylesAndTemplatesCustomizingBoxesItemtemplate : Window
    {
        public StylesAndTemplatesCustomizingBoxesItemtemplate()
        {
            this.InitializeComponent();
        }

        // >> radautocompletebox-styles-and-templates-customizing-boxes-itemtemplate-creation_of_the_business_object-cs
        public class Country
        {
            public string Name { get; set; }
            public string Capital { get; set; }
            public Continent Continent { get; set; }
            public string Flag { get; set; }
        }
        // << radautocompletebox-styles-and-templates-customizing-boxes-itemtemplate-creation_of_the_business_object-cs

        public class Continent
        {
            public string Name { get; set; }
            public string Code { get; set; }
        }
    }
}