using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.CollectionNavigator
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }
    }

    public class MyViewModel
    {
        public ObservableCollection<Club> Clubs { get; private set; }

        public MyViewModel()
        {
            this.Clubs = new ObservableCollection<Club>();
        }
    }

    public class Club
    {
        public string Name { get; set; }
    }
}