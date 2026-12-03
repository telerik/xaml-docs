using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Documents.Spreadsheet.Expressions.Functions;
using static System.Net.Mime.MediaTypeNames;

namespace WpfApplication.SamplesCS.PanelBar
{
    public partial class FeaturesTextSearchNavigation : Window
    {
        // >> radpanelbar-features-text-search-navigation-block_3-xaml
        public FeaturesTextSearchNavigation()
        {
            Telerik.Windows.Controls.TextSearch.AutoCompleteTimeout = new TimeSpan(1500);
            this.InitializeComponent();
        }
        //<< radpanelbar-features-text-search-navigation-block_3-xaml

    }
}