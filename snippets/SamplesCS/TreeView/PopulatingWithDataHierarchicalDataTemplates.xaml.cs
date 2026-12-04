using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.Linq;

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class MainWindow : Window
    {

        // >> radtreeview-populating-with-data-hierarchical-data-templates-block_1-cs
        public class MyItem
        {
            public string Title { get; set; }
            public MyItem()
            {
                SubItems = new ObservableCollection<MyItem>();
            }
            public ObservableCollection<MyItem> SubItems { get; set; }
        }

        public class MyViewModel : ViewModelBase
        {
            public ObservableCollection<MyItem> Data { get; set; }
            public MyViewModel()
            {
                Data = new ObservableCollection<MyItem>();
                GetData();
            }

            private void GetData()
            {
                foreach (var num in Enumerable.Range(1, 5))
                {
                    var item = new MyItem();
                    item.Title = string.Format("{0} {1}", "Item", num);
                    for (int i = 0; i < 5; i++)
                    {
                        var child = new MyItem();
                        child.Title = string.Format("{0} {1}'s {2}", "Item", num, i);
                        item.SubItems.Add(child);
                        for (int j = 0; j < 3; j++)
                        {
                            var grandChild = new MyItem();
                            grandChild.Title = string.Format("{0} {1} : {2}'s {3}", "Item", num, i, j);
                            child.SubItems.Add(grandChild);
                        }
                    }
                    Data.Add(item);
                }
            }
        }
        // << radtreeview-populating-with-data-hierarchical-data-templates-block_1-cs

        // >> radtreeview-populating-with-data-hierarchical-data-templates-block_4-cs
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new MyViewModel();
        }
        // << radtreeview-populating-with-data-hierarchical-data-templates-block_4-cs

    }
}