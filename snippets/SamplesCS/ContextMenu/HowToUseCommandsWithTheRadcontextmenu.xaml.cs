using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace WpfApplication.SamplesCS.ContextMenu
{
    public class DataItem
    {
        public DataItem()
        {
        }
        public DataItem(string text)
        {
            this.Text = text;
        }
        public string Text { get; set; }
    }

    public partial class HowToUseCommandsWithTheRadcontextmenu : Window
    {
        public HowToUseCommandsWithTheRadcontextmenu()
        {
            this.InitializeComponent();
        }

        // >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_2-cs
        public class ExampleViewModel : INotifyPropertyChanged
        {
            private DataItem selectedItem;
            public ExampleViewModel()
            {
                this.InitItems();
            }
            public event PropertyChangedEventHandler PropertyChanged;
            public ObservableCollection<DataItem> Items
            {
                get;
                set;
            }
            public DataItem SelectedItem
            {
                get
                {
                    return this.selectedItem;
                }
                set
                {
                    if (this.selectedItem != value)
                    {
                        this.selectedItem = value;
                        this.OnNotifyPropertyChanged("SelectedItem");
                    }
                }
            }
            private void OnNotifyPropertyChanged(string propertyName)
            {
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
            private void InitItems()
            {
                ObservableCollection<DataItem> items = new ObservableCollection<DataItem>();
                items.Add(new DataItem("Item 1"));
                items.Add(new DataItem("Item 2"));
                items.Add(new DataItem("Item 3"));
                this.Items = items;
            }
        }
        // << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_2-cs

        public class Default_Cs : Window
        {
            private void InitializeComponent() { }

            // >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_3-cs
            private ExampleViewModel viewModel;
            public Default_Cs()
            {
                InitializeComponent();
                this.viewModel = new ExampleViewModel();
                this.DataContext = viewModel;
            }
            // << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_3-cs
        }

        // >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_6-cs
        private void RadContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            System.Windows.Controls.ListBoxItem item = this.radContextMenu.GetClickedElement<System.Windows.Controls.ListBoxItem>();
            if (item != null)
            {
                this.listBox.SelectedItem = item.DataContext;
            }
            else
            {
                this.listBox.SelectedItem = null;
            }
        }
        // << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_6-cs

        public static class ExampleViewModelHost
        {
            public class ExampleViewModel
            {
                private ObservableCollection<DataItem> Items { get; set; }
                private DataItem selectedItem;
                private DataItem SelectedItem
                {
                    get { return this.selectedItem; }
                    set { this.selectedItem = value; }
                }
                private void InitItems()
                {
                    this.Items = new ObservableCollection<DataItem>();
                }

                // >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_7-cs
                public RoutedUICommand MoveUpCommand
                {
                    get;
                    private set;
                }
                public RoutedUICommand MoveDownCommand
                {
                    get;
                    private set;
                }
                // << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_7-cs

                // >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_8-cs
                public ExampleViewModel()
                {
                    this.MoveUpCommand = new RoutedUICommand("Move Up", "MoveUp", typeof(ExampleViewModel));
                    this.MoveDownCommand = new RoutedUICommand("Move Down", "MoveDown", typeof(ExampleViewModel));
                    this.InitItems();
                }
                // << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_8-cs

                // >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_10-cs
                public void MoveUp(object sender, ExecutedRoutedEventArgs e)
                {
                    if (this.SelectedItem == null || this.Items.IndexOf(this.SelectedItem as DataItem) == 0)
                    {
                        return;
                    }
                    DataItem item = this.SelectedItem;
                    int index = this.Items.IndexOf(item as DataItem);
                    this.Items.Remove(item as DataItem);
                    this.Items.Insert(index - 1, item as DataItem);
                    this.SelectedItem = item;
                }
                public void MoveDown(object sender, ExecutedRoutedEventArgs e)
                {
                    if (this.SelectedItem == null || this.Items.IndexOf(this.SelectedItem as DataItem) == this.Items.Count - 1)
                    {
                        return;
                    }
                    DataItem item = this.SelectedItem;
                    int index = this.Items.IndexOf(item as DataItem);
                    this.Items.Remove(item as DataItem);
                    this.Items.Insert(index + 1, item as DataItem);
                    this.SelectedItem = item;
                }
                // << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_10-cs

                // >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_11-cs
                public CommandBindingCollection GetCommandBindings()
                {
                    CommandBindingCollection bindings = new CommandBindingCollection();
                    bindings.Add(new CommandBinding(this.MoveUpCommand, this.MoveUp));
                    bindings.Add(new CommandBinding(this.MoveDownCommand, this.MoveDown));
                    return bindings;
                }
                // << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_11-cs
            }

            public class Default_Cs : Window
            {
                private void InitializeComponent() { }
                private ExampleViewModel viewModel;

                // >> radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_13-cs
                public Default_Cs()
                {
                    InitializeComponent();
                    this.viewModel = new ExampleViewModel();
                    this.DataContext = viewModel;

                    CommandBindingCollection collection = this.viewModel.GetCommandBindings();
                    foreach (CommandBinding commandBinding in collection)
                    {
                        CommandManager.RegisterClassCommandBinding(typeof(ListBoxItem), commandBinding);
                    }
                }
                // << radcontextmenu-how-to-use-commands-with-the-radcontextmenu-block_13-cs
            }
        }
    }
}