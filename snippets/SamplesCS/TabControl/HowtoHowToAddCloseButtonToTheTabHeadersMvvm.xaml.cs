using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System;

namespace WpfApplication.SamplesCS.TabControl
{
    public partial class HowtoHowToAddCloseButtonToTheTabHeadersMvvm : Window
    {
        public HowtoHowToAddCloseButtonToTheTabHeadersMvvm()
        {
            this.InitializeComponent();
        }

        // >> radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-mvvm-block_1-cs
        public class MainViewModel
        {
            public MainViewModel()
            {
                this.Tabs = new ObservableCollection<TabViewModel>();
                this.AddItem(null);
            }

            public ObservableCollection<TabViewModel> Tabs
            {
                get;
                private set;
            }

            public void AddItem(TabViewModel sender)
            {
                TabViewModel newTabItem = new TabViewModel(this);
                newTabItem.Header = "New Tab";
                newTabItem.IsSelected = true;
                if (sender != null)
                {
                    int insertIndex = this.Tabs.IndexOf(sender) + 1;
                    this.Tabs.Insert(insertIndex, newTabItem);
                }
                else
                {
                    this.Tabs.Add(newTabItem);
                }
            }

            public void RemoveItem(TabViewModel tabItem)
            {
                this.Tabs.Remove(tabItem);
                tabItem.Dispose();
            }
        }
        // << radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-mvvm-block_1-cs

        // >> radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-mvvm-block_3-cs
        public class TabViewModel : INotifyPropertyChanged, IDisposable
        {
            private bool isSelected;
            private readonly MainViewModel mainViewModel;

            public TabViewModel(MainViewModel mainViewModel)
            {
                this.mainViewModel = mainViewModel;
                this.mainViewModel.Tabs.CollectionChanged += this.Tabs_CollectionChanged;

                this.AddItemCommand = new DelegateCommand(
                    delegate
                    {
                        this.mainViewModel.AddItem(this);
                    },
                    delegate
                    {
                        return this.mainViewModel.Tabs.Count < 5;
                    });

                this.RemoveItemCommand = new DelegateCommand(
                    delegate
                    {
                        this.mainViewModel.RemoveItem(this);
                    },
                    delegate
                    {
                        return this.mainViewModel.Tabs.Count > 1;
                    });
            }

            public void Dispose()
            {
                this.mainViewModel.Tabs.CollectionChanged -= this.Tabs_CollectionChanged;
            }

            void Tabs_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
            {
                this.AddItemCommand.InvalidateCanExecute();
                this.RemoveItemCommand.InvalidateCanExecute();
            }

            public string Header
            {
                get;
                set;
            }

            public bool IsSelected
            {
                get
                {
                    return this.isSelected;
                }
                set
                {
                    if (this.isSelected != value)
                    {
                        this.isSelected = value;
                        this.OnPropertyChanged("IsSelected");
                    }
                }
            }

            public DelegateCommand AddItemCommand { get; set; }
            public DelegateCommand RemoveItemCommand { get; set; }

            public event PropertyChangedEventHandler PropertyChanged;

            private void OnPropertyChanged(string propertyName)
            {
                if (this.PropertyChanged != null)
                {
                    this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }
        // << radtabcontrol-howto-how-to-add-close-button-to-the-tab-headers-mvvm-block_3-cs

    }
}