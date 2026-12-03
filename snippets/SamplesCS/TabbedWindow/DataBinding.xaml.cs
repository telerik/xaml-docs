using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TabbedWindow
{
    public partial class DataBinding : Window
    {
        public DataBinding()
        {
            this.InitializeComponent();
        }

    }
}

namespace DataBinding
{
    public partial class TabbedWindow : RadTabbedWindow
    {
        public TabbedWindow()
        {
            // InitializeComponent();
        }
    }

    // >> radtabbedwindow-data-binding-block_1-cs
    public class Tab : ViewModelBase
    {
        private string header;
        private string content;

        public string Header
        {
            get { return this.header; }
            set
            {
                if (value != this.header)
                {
                    this.header = value;
                    this.OnPropertyChanged("Header");
                }
            }
        }

        public string Content
        {
            get { return this.content; }
            set
            {
                if (value != this.content)
                {
                    this.content = value;
                    this.OnPropertyChanged("Content");
                }
            }
        }
    }
    // << radtabbedwindow-data-binding-block_1-cs

    // >> radtabbedwindow-data-binding-block_2-cs
    public class TabbedWindowViewModel : ViewModelBase
    {
        private ObservableCollection<Tab> tabs;

        public ObservableCollection<Tab> Tabs
        {
            get
            {
                if (this.tabs == null)
                {
                    this.tabs = new ObservableCollection<Tab>();
                    this.tabs.Add(new Tab() { Header = "Progress", Content = "Progress Content" });
                    this.tabs.Add(new Tab() { Header = "Microsoft", Content = "Microsoft Content" });
                    this.tabs.Add(new Tab() { Header = "Google", Content = "Google Content" });
                }

                return this.tabs;
            }
        }
    }
    // << radtabbedwindow-data-binding-block_2-cs
}