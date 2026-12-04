using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.PanelBar
{
    public partial class HowtoObjectData : Window
    {
        public HowtoObjectData()
        {
            this.InitializeComponent();

            // >> radpanelbar-howto-object-data-block_2-cs
            List<string> myListDataSource = new List<string>();
            myListDataSource.Add("Item 1");
            myListDataSource.Add("Item 2");
            myListDataSource.Add("Item 3");

            this.DataContext = myListDataSource;
            // << radpanelbar-howto-object-data-block_2-cs
        }



        // >> radpanelbar-howto-object-data-block_4-cs
        public class SampleItem : ViewModelBase
        {
            private string text;
            private ObservableCollection<SampleItem> items;

            public string Text
            {
                get
                {
                    return this.text;
                }

                set
                {
                    if (this.text != value)
                    {
                        this.text = value;
                        this.OnPropertyChanged("Text");
                    }
                }
            }

            public ObservableCollection<SampleItem> Items
            {
                get
                {
                    return this.items;
                }

                set
                {
                    if (this.items != value)
                    {
                        this.items = value;
                        this.OnPropertyChanged("Items");
                    }
                }
            }
        }
        public void SetDataContext()
        {
            var source = new ObservableCollection<SampleItem>();
            for (int i = 1; i <= 3; i++)
            {
                var secondLevelItems = new ObservableCollection<SampleItem>() { new SampleItem() { Text = "Second level " + i } };
                source.Add(new SampleItem() { Text = "First level " + i, Items = secondLevelItems });
            }

            this.DataContext = source;
        }
        // << radpanelbar-howto-object-data-block_4-cs

    }
}