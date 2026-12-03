using Telerik.Windows.Controls;
using Telerik.Windows.Controls.TabbedWindow;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TabbedWindow
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }

        private class Block1Container
        {
            private int TotalTabCount = 0;
            private int MaxTabCount = 10;
            private ObservableCollection<object> Items = new ObservableCollection<object>();

            // >> radtabbedwindow-events-block_1-cs
            private void RadTabbedWindow_AddingNewTab(object sender, TabControlAddingNewTabEventArgs e)
            {
                if (this.TotalTabCount > this.MaxTabCount) // replace with your cancel condition
                {
                    e.Cancel = true;
                }
                else
                {
                    e.Item = new Person("P " + this.Items.Count);
                }
            }
            // << radtabbedwindow-events-block_1-cs
        }

        private class Block3Container
        {
            // >> radtabbedwindow-events-block_3-cs
            private void RadTabbedWindow_AddingNewTab(object sender, TabControlAddingNewTabEventArgs e)
            {
                RadTabItem tabItem = e.Item as RadTabItem;
                if (tabItem != null)
                {
                    tabItem.Header = "New tab";
                    tabItem.Content = "Empty tab";
                }
            }
            // << radtabbedwindow-events-block_3-cs
        }

        private class Block5Container
        {
            private void MainWindow_AddingNewTab(object sender, AddingNewTabEventArgs e)
            {
            }

            // >> radtabbedwindow-events-block_5-cs
            private void MainWindow_TabbedWindowCreating(object sender, TabbedWindowCreatingEventArgs e)
            {
                var tab = e.DraggedItem as RadTabItem;
                if (tab != null && tab.Header.ToString() == "Progress") // replace with your cancel condition
                {
                    e.Cancel = true;
                }
                else
                {
                    e.NewWindow.AddingNewTab += this.MainWindow_AddingNewTab; // the AddingNewTab handler of the main RadTabbedWindow
                }
            }
            // << radtabbedwindow-events-block_5-cs
        }

        private class Block7Container
        {
            // >> radtabbedwindow-events-block_7-cs
            private void MainWindow_TabbedWindowCreating(object sender, TabbedWindowCreatingEventArgs e)
            {
                var tabItem = e.DraggedItem as MyTabItem;
                if (tabItem != null && tabItem.Header == "Progress")
                {
                    e.NewWindow.ItemsSource = null;
                }
                else if (tabItem != null && tabItem.Header == "Microsoft")
                {
                    var collection = e.NewWindow.ItemsSource as ObservableCollection<object>;
                    if (collection != null)
                    {
                        collection.Add(new MyTabItem() { Header = "My tab 1" });
                        collection.Add(new MyTabItem() { Header = "My tab 2" });
                    }
                }
                else
                {
                    var collection = new ObservableCollection<Person>();
                    collection.Add(new Person() { Name = "John Doe", Age = 23 });
                    e.NewWindow.ItemsSource = collection;
                    e.NewWindow.DisplayMemberPath = "Name";
                }
            }
            // << radtabbedwindow-events-block_7-cs
        }

    }

    public class TabControlAddingNewTabEventArgs : System.EventArgs
    {
        public bool Cancel { get; set; }
        public object Item { get; set; }
    }

    public class Person
    {
        public Person()
        {
        }

        public Person(string name)
        {
            this.Name = name;
        }

        public string Name { get; set; }
        public int Age { get; set; }
    }

    public class MyTabItem
    {
        public string Header { get; set; }
    }
}