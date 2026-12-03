using System;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.ComboBox
{
    public partial class FeaturesTextsearch : Window
    {
        public FeaturesTextsearch()
        {
            this.InitializeComponent();
            // >> radcombobox-features-textsearch-example_1_setting_textsearch_autocompletetimeout-cs
            Telerik.Windows.Controls.TextSearch.AutoCompleteTimeout = TimeSpan.FromSeconds(2);
            // << radcombobox-features-textsearch-example_1_setting_textsearch_autocompletetimeout-cs
        }


    }
}