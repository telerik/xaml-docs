using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();
            // >> radcardview-features-selection-example_1_setting_selecteditem_in_code-cs
            var itemsSource = (ObservableCollection<MyDataItem>)this.cardView.ItemsSource;
            var firstItem = itemsSource[0];
            this.cardView.SelectedItem = firstItem;
            // << radcardview-features-selection-example_1_setting_selecteditem_in_code-cs
        }


    }
}