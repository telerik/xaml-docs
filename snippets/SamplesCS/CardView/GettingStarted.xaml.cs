using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class GettingStartedWindow : Window
    {

        // >> radcardview-getting-started-example_1_creating_card_model-cs
        public class CardInfo
        {
            public string Header { get; set; }
            public string Name { get; set; }
            public int Number { get; set; }
        }
        // << radcardview-getting-started-example_1_creating_card_model-cs

        // >> radcardview-getting-started-example_3_populating_the_control_with_data-cs
        public GettingStartedWindow()
        {
            InitializeComponent();
            var source = new ObservableCollection<CardInfo>();
            for (int i = 0; i < 6; i++)
            {
                source.Add(new CardInfo() { Header = "Card " + i, Name = "Name " + i, Number = i });
            }
            this.cardView.ItemsSource = source;
        }
        // << radcardview-getting-started-example_3_populating_the_control_with_data-cs
    }
}