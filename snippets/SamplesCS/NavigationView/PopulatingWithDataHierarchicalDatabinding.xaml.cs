using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.NavigationView
{
    public partial class PopulatingWithDataHierarchicalDatabinding : Window
    {
        public PopulatingWithDataHierarchicalDatabinding()
        {
            this.InitializeComponent();
        }

        // >> radnavigationview-populating-with-data-hierarchical-databinding-block_1-cs
        public class NavigationItemModel
        {
            public string Title { get; set; }
            public string IconGlyph { get; set; }
            public ObservableCollection<NavigationItemModel> Children { get; set; }
        }
        // << radnavigationview-populating-with-data-hierarchical-databinding-block_1-cs

        // >> radnavigationview-populating-with-data-hierarchical-databinding-block_2-cs
        public void PopulateWithItems()
        {
            var source = new ObservableCollection<NavigationItemModel>()
            {
                new NavigationItemModel()
                {
                    Title = "Accounts",
                    IconGlyph = "&#xe81b;",
                    Children = new ObservableCollection<NavigationItemModel>()
                    {
                        new NavigationItemModel() { Title = "Martin Ivanov (mi@prgs.com)", IconGlyph = "&#xe801;" },
                        new NavigationItemModel() { Title = "Jon Doe (jd@prgs.com)", IconGlyph = "&#xe801;" },
                    }
                },
                new NavigationItemModel()
                {
                    Title = "Folders",
                    IconGlyph = "&#xe900;",
                    Children = new ObservableCollection<NavigationItemModel>()
                    {
                        new NavigationItemModel() { Title = "Inbox", IconGlyph = "&#xe802;" },
                        new NavigationItemModel() { Title = "Drafts", IconGlyph = "&#xe906;" },
                        new NavigationItemModel() { Title = "Sent Items", IconGlyph = "&#xe101;" },
                        new NavigationItemModel() { Title = "Deleted Items", IconGlyph = "&#xe10c;" },
                    }
                }
            };

            this.DataContext = source;
        }
        // << radnavigationview-populating-with-data-hierarchical-databinding-block_2-cs



    }
}