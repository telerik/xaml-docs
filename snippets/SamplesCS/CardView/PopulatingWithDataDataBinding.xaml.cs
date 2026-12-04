using System;
using System.Collections.ObjectModel;
using System.Windows;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.CardView
{
    public partial class MainWindowExample : Window
    {
        // >> radcardview-populating-with-data-data-binding-example_2_setting_the_data_context-cs
        public MainWindowExample()
        {
            InitializeComponent();
            this.DataContext = new MainViewModel();
        }
        // << radcardview-populating-with-data-data-binding-example_2_setting_the_data_context-cs

        // >> radcardview-populating-with-data-data-binding-example_1_defining_the_model-cs
        public class CardInfo
        {
            public string Header { get; set; }
            public string Name { get; set; }
            public int Number { get; set; }
            public string Category { get; set; }
        }

        public class MainViewModel
        {
            public ObservableCollection<CardInfo> Items { get; set; }
            public MainViewModel()
            {
                int counter = 0;
                Items = new ObservableCollection<CardInfo>();
                for (int g = 0; g < 3; g++)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        Items.Add(new CardInfo()
                        {
                            Header = "Card " + counter,
                            Name = "Name " + counter,
                            Number = counter,
                            Category = "Category " + g
                        });
                        counter++;
                    }
                }
            }
        }
        // << radcardview-populating-with-data-data-binding-example_1_defining_the_model-cs




    }
}