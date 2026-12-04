using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.NavigationView
{
    public partial class PopulatingWithDataDatabinding : Window
    {
        public PopulatingWithDataDatabinding()
        {
            this.InitializeComponent();
        }

        // >> radnavigationview-populating-with-data-databinding-block_1-cs
        public class NavigationItemModel
        {
            public string Title { get; set; }
            public string IconGlyph { get; set; }
        }

        public class MainViewModel
        {
            private readonly string[] glyphStrings = new string[] { "&#xe501;", "&#xe13d;", "&#xe500;" };

            public ObservableCollection<NavigationItemModel> Items { get; set; }


            public MainViewModel()
            {
                this.Items = new ObservableCollection<NavigationItemModel>();

                for (int i = 1; i <= 3; i++)
                {
                    var glyphString = this.glyphStrings[i - 1];
                    this.Items.Add(new NavigationItemModel() { Title = "Item " + i, IconGlyph = glyphString });
                }
            }
        }
        // << radnavigationview-populating-with-data-databinding-block_1-cs

    }
}