using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.TreeView.HowToBringPathIntoView;

namespace WpfApplication.SamplesCS.TreeView
{
    public static class SampleViewModelExtensions
    {
        public static HowToBringPathIntoView.BusinessItem GetItemByName(this HowToBringPathIntoView.SampleViewModel vm, string name)
        {
            return null;
        }
    }

    public partial class Example
    {
        private RadTreeView myTreeView;
        private TextBox textBox;
        private void InitializeComponent()
        {
        }
    }

    public partial class HowToBringPathIntoView : Window
    {


        public HowToBringPathIntoView()
        {
            this.InitializeComponent();
        }

        // >> radtreeview-how-to-bring-path-into-view-block_1-cs
        public class BusinessItem
        {
            public BusinessItem(BusinessItem parent)
            {
                this.Items = new ObservableCollection<BusinessItem>();
                this.Parent = parent;
            }

            public ObservableCollection<BusinessItem> Items { get; set; }
            public BusinessItem Parent { get; private set; }
            public string Name { get; set; }
            public bool IsSelected { get; set; }

            public string GetPath()
            {
                string path = this.Name;
                BusinessItem nextParent = this.Parent;

                while (nextParent != null)
                {
                    path = nextParent.Name + @"\" + path;
                    nextParent = nextParent.Parent;
                }

                return path;
            }
        }
        // << radtreeview-how-to-bring-path-into-view-block_1-cs



        // >> radtreeview-how-to-bring-path-into-view-block_5-cs
        public class SampleViewModel : ObservableCollection<BusinessItem>
        {
            public SampleViewModel()
            {
                for (int i = 0; i < 100; i++)
                {
                    BusinessItem bi1 = new BusinessItem(null)
                    {
                        Name = i.ToString(),
                        IsSelected = false
                    };

                    for (int j = 0; j < 5; j++)
                    {
                        BusinessItem bi2 = new BusinessItem(bi1)
                        {
                            Name = bi1.Name + "." + j,
                            IsSelected = false
                        };

                        for (int k = 0; k < 5; k++)
                        {
                            BusinessItem bi3 = new BusinessItem(bi2)
                            {
                                Name = bi2.Name + "." + k,
                                IsSelected = false
                            };
                            bi2.Items.Add(bi3);

                            for (int l = 0; l < 5; l++)
                            {
                                BusinessItem bi4 = new BusinessItem(bi3)
                                {
                                    Name = bi3.Name + "." + l,
                                    IsSelected = false
                                };
                                bi3.Items.Add(bi4);
                            }
                        }

                        bi1.Items.Add(bi2);
                    }

                    this.Add(bi1);
                }
            }
        }
        // << radtreeview-how-to-bring-path-into-view-block_5-cs

        private void BringItem(object sender, RoutedEventArgs e)
        {

        }

        private void AddItem(object sender, RoutedEventArgs e)
        {

        }
    }
    class WrapperClass2
    {
        // >> radtreeview-how-to-bring-path-into-view-block_7-cs
        public class SampleViewModel : ObservableCollection<BusinessItem>
        {
            public BusinessItem GetItemByName(string name)
            {
                BusinessItem item = null;
                string[] parts = name == null ? new string[] { "0" } : name.Split('.');
                foreach (string s in parts)
                {
                    try
                    {
                        int index = Int32.Parse(s);

                        if (item == null)
                        {
                            item = (index >= 0 && index < this.Items.Count) ? this[index] : null;
                        }
                        else
                        {
                            item = (index >= 0 && index < item.Items.Count) ? item.Items[index] : null;
                        }
                    }
                    catch
                    {
                        item = null;
                        break;
                    }
                }

                return item;
            }
        }

        // << radtreeview-how-to-bring-path-into-view-block_7-cs
    }

    class WrapperClass
    {


        RadTreeView myTreeView;
        TextBox parentBox;
        TextBox textBox;

        // >> radtreeview-how-to-bring-path-into-view-block_12-cs
        private SampleViewModel sampleVM;
        public void SetDataSource()
        {
            sampleVM = new SampleViewModel();
            myTreeView.ItemsSource = sampleVM;

            this.textBox.Text = "90.3.3.3";

            BusinessItem item = this.sampleVM.GetItemByName(this.textBox.Text);
            if (item != null)
            {
                item.IsSelected = true;
                string path = item.GetPath();
                myTreeView.BringPathIntoView(path);
            }
        }

        // << radtreeview-how-to-bring-path-into-view-block_12-cs

        // >> radtreeview-how-to-bring-path-into-view-block_14-cs
        private void BringItem(object sender, RoutedEventArgs e)
        {
            BusinessItem item = this.sampleVM.GetItemByName(this.textBox.Text);
            if (item != null)
            {
                item.IsSelected = true;
                string path = item.GetPath();
                myTreeView.BringPathIntoView(path);
            }
        }
        // << radtreeview-how-to-bring-path-into-view-block_14-cs

        // >> radtreeview-how-to-bring-path-into-view-block_16-cs
        private void AddItem(object sender, RoutedEventArgs e)
        {
            BusinessItem parent = this.sampleVM.GetItemByName(this.parentBox.Text);

            if (parent != null)
            {
                BusinessItem newItem = new BusinessItem(parent)
                {
                    Name = parent.Name + "." + parent.Items.Count,
                    IsSelected = true
                };

                parent.Items.Add(newItem);

                string path = newItem.GetPath();
                this.myTreeView.BringPathIntoView(path);
            }
        }
        // << radtreeview-how-to-bring-path-into-view-block_16-cs

    }
    class WrapperClass3
    {
        // >> radtreeview-how-to-bring-path-into-view-block_3-cs
        public class BusinessItem : INotifyPropertyChanged
        {
            private bool selected;
            public bool IsSelected
            {
                get
                {
                    return selected;
                }
                set
                {
                    if (value != selected)
                    {
                        selected = value;
                        OnPropertyChanged("IsSelected");
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(String propertyName)
            {
                if (PropertyChanged != null)
                {
                    PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
                }
            }
        }
        // << radtreeview-how-to-bring-path-into-view-block_3-cs


    }
}