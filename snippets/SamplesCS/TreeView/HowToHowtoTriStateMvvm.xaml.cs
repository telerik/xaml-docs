using Telerik.Windows.Controls;
using System.Windows;
using System.Linq;

namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage1
{
    // >> radtreeview-how-to-howto-tri-state-mvvm-block_1-cs
    using System;
    using System.Collections.ObjectModel;
    using Telerik.Windows.Controls;
    using System.Linq;

    namespace TreeViewMVVMCheckBoxSample.ViewModels
    {
        public class CategoryViewModel : ViewModelBase
        {
            private string _name;
            private bool? _isChecked;

            private ObservableCollection<CategoryViewModel> _subCategories = null;

            public string Name
            {
                get
                {
                    return this._name;
                }
                set
                {
                    this._name = value;
                }
            }
            public bool? IsChecked
            {
                get
                {
                    return this._isChecked;
                }
                set
                {
                    if (this._isChecked != value)
                    {
                        this._isChecked = value;
                        OnPropertyChanged("IsChecked");
                    }
                }
            }

            public ObservableCollection<CategoryViewModel> SubCategories
            {
                get
                {
                    if (this._subCategories == null)
                    {
                        this._subCategories = new ObservableCollection<CategoryViewModel>();
                    }
                    return this._subCategories;
                }
            }
        }
    }
    // << radtreeview-how-to-howto-tri-state-mvvm-block_1-cs

    public class ViewModelBase : System.ComponentModel.INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
            }
        }
    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage2
{
    public class CategoryViewModel
    {
        // >> radtreeview-how-to-howto-tri-state-mvvm-block_3-cs
        private CategoryViewModel parentItem;
        // << radtreeview-how-to-howto-tri-state-mvvm-block_3-cs
    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage3
{
    public class CategoryViewModel
    {
        private System.Collections.ObjectModel.ObservableCollection<CategoryViewModel> _subCategories = new System.Collections.ObjectModel.ObservableCollection<CategoryViewModel>();
        public System.Collections.ObjectModel.ObservableCollection<CategoryViewModel> SubCategories { get { return this._subCategories; } }
        public bool? IsChecked { get; set; }

        // >> radtreeview-how-to-howto-tri-state-mvvm-block_5-cs
        private void UpdateChildrenCheckState()
        {
            foreach (var item in this.SubCategories)
            {
                if (this.IsChecked != null)
                {
                    item.IsChecked = this.IsChecked;
                }
            }
        }
        // << radtreeview-how-to-howto-tri-state-mvvm-block_5-cs
    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage4
{
    public class CategoryViewModel
    {
        private System.Collections.ObjectModel.ObservableCollection<CategoryViewModel> _subCategories = new System.Collections.ObjectModel.ObservableCollection<CategoryViewModel>();
        public System.Collections.ObjectModel.ObservableCollection<CategoryViewModel> SubCategories { get { return this._subCategories; } }
        public bool? IsChecked { get; set; }

        // >> radtreeview-how-to-howto-tri-state-mvvm-block_7-cs
        private bool? DetermineCheckState()
        {
            bool allChildrenChecked = this.SubCategories.Count(x => x.IsChecked == true) == this.SubCategories.Count;
            if (allChildrenChecked)
            {
                return true;
            }

            bool allChildrenUnchecked = this.SubCategories.Count(x => x.IsChecked == false) == this.SubCategories.Count;
            if (allChildrenUnchecked)
            {
                return false;
            }

            return null;
        }
        // << radtreeview-how-to-howto-tri-state-mvvm-block_7-cs
    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage5
{
    using System.Linq;

    public class CategoryViewModel
    {
        private bool? _isChecked;
        private CategoryViewModel parentItem;
        private System.Collections.ObjectModel.ObservableCollection<CategoryViewModel> _subCategories = new System.Collections.ObjectModel.ObservableCollection<CategoryViewModel>();
        public System.Collections.ObjectModel.ObservableCollection<CategoryViewModel> SubCategories { get { return this._subCategories; } }

        private void OnPropertyChanged(string propertyName)
        {
        }

        private void UpdateChildrenCheckState()
        {
        }

        private bool? DetermineCheckState()
        {
            return null;
        }

        // >> radtreeview-how-to-howto-tri-state-mvvm-block_9-cs
        public bool? IsChecked
        {
            get
            {
                return this._isChecked;
            }
            set
            {
                if (this._isChecked != value)
                {
                    this._isChecked = value;
                    this.UpdateCheckState();
                    OnPropertyChanged("IsChecked");
                }
            }
        }

        private void UpdateCheckState()
        {
            // update all children:
            if (this.SubCategories.Count != 0)
            {
                this.UpdateChildrenCheckState();
            }
            //update parent item
            if (this.parentItem != null)
            {
                bool? parentIsChecked = this.parentItem.DetermineCheckState();
                this.parentItem.IsChecked = parentIsChecked;
            }
        }
        // << radtreeview-how-to-howto-tri-state-mvvm-block_9-cs
    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmStage6
{
    public class CategoryViewModel
    {
        private bool? _isChecked;

        private void OnPropertyChanged(string propertyName)
        {
        }

        private void UpdateCheckState()
        {
        }

        // >> radtreeview-how-to-howto-tri-state-mvvm-block_11-cs
        private bool reentrancyCheck = false;
        public bool? IsChecked
        {
            get
            {
                return this._isChecked;
            }
            set
            {
                if (this._isChecked != value)
                {
                    if (reentrancyCheck)
                        return;
                    this.reentrancyCheck = true;
                    this._isChecked = value;
                    this.UpdateCheckState();
                    OnPropertyChanged("IsChecked");
                    this.reentrancyCheck = false;
                }
            }
        }
        // << radtreeview-how-to-howto-tri-state-mvvm-block_11-cs
    }
}

namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmFinalBlock13
{
    // >> radtreeview-how-to-howto-tri-state-mvvm-block_13-cs
    using System;
    using System.Collections.ObjectModel;
    using Telerik.Windows.Controls;
    using System.Linq;

    namespace TreeViewMVVMCheckBoxSample.ViewModels
    {
        public class CategoryViewModel : ViewModelBase
        {
            private string _name;
            private bool? _isChecked;
            private bool reentrancyCheck = false;
            private CategoryViewModel parentItem;

            private ObservableCollection<CategoryViewModel> _subCategories = null;

            public string Name
            {
                get
                {
                    return this._name;
                }
                set
                {
                    this._name = value;
                }
            }
            public bool? IsChecked
            {
                get
                {
                    return this._isChecked;
                }
                set
                {
                    if (this._isChecked != value)
                    {
                        if (reentrancyCheck)
                            return;
                        this.reentrancyCheck = true;
                        this._isChecked = value;
                        this.UpdateCheckState();
                        OnPropertyChanged("IsChecked");
                        this.reentrancyCheck = false;
                    }
                }
            }

            public ObservableCollection<CategoryViewModel> SubCategories
            {
                get
                {
                    if (this._subCategories == null)
                    {
                        this._subCategories = new ObservableCollection<CategoryViewModel>();
                    }
                    return this._subCategories;
                }
            }

            public CategoryViewModel(CategoryViewModel parent)
            {
                this.parentItem = parent;
            }

            private void UpdateCheckState()
            {
                // update all children:
                if (this.SubCategories.Count != 0)
                {
                    this.UpdateChildrenCheckState();
                }
                //update parent item
                if (this.parentItem != null)
                {
                    bool? parentIsChecked = this.parentItem.DetermineCheckState();
                    this.parentItem.IsChecked = parentIsChecked;

                }
            }

            private void UpdateChildrenCheckState()
            {
                foreach (var item in this.SubCategories)
                {
                    if (this.IsChecked != null)
                    {
                        item.IsChecked = this.IsChecked;
                    }
                }
            }

            private bool? DetermineCheckState()
            {
                bool allChildrenChecked = this.SubCategories.Count(x => x.IsChecked == true) == this.SubCategories.Count;
                if (allChildrenChecked)
                {
                    return true;
                }

                bool allChildrenUnchecked = this.SubCategories.Count(x => x.IsChecked == false) == this.SubCategories.Count;
                if (allChildrenUnchecked)
                {
                    return false;
                }

                return null;
            }
        }
    }
    // << radtreeview-how-to-howto-tri-state-mvvm-block_13-cs
}

namespace WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmFinalBlock15
{
    using WpfApplication.SamplesCS.TreeView.HowToHowtoTriStateMvvmFinalBlock13.TreeViewMVVMCheckBoxSample.ViewModels;
    // >> radtreeview-how-to-howto-tri-state-mvvm-block_15-cs
    using System;
    using System.Collections.ObjectModel;

    namespace TreeViewMVVMCheckBoxSample.ViewModels
    {
        public class MainViewModel
        {
            public ObservableCollection<CategoryViewModel> Categories { get; set; }

            public MainViewModel()
            {
                Categories = new ObservableCollection<CategoryViewModel>();

                CategoryViewModel beverages = new CategoryViewModel(null);
                beverages.Name = "Bevereges";

                for (int i = 0; i < 5; i++)
                {
                    CategoryViewModel prod = new CategoryViewModel(beverages)
                    {
                        Name = String.Format("Beverage {0}", i),
                        IsChecked = false
                    };

                    for (int j = 0; j < 3; j++)
                    {
                        prod.SubCategories.Add(new CategoryViewModel(prod)
                        {
                            Name = String.Format("SubBeverage {0}.{1}", i, j),
                            IsChecked = false
                        });
                    }
                    beverages.SubCategories.Add(prod);
                }
                Categories.Add(beverages);


                CategoryViewModel confections = new CategoryViewModel(null);
                confections.Name = "Confections";
                for (int i = 0; i < 7; i++)
                {
                    confections.SubCategories.Add(new CategoryViewModel(confections)
                    {
                        Name = String.Format("Confection {0}", i),
                        IsChecked = false
                    });
                }
                Categories.Add(confections);

                CategoryViewModel condiments = new CategoryViewModel(null);
                condiments.Name = "Condiments";
                for (int i = 0; i < 3; i++)
                {
                    condiments.SubCategories.Add(new CategoryViewModel(condiments)
                    {
                        Name = String.Format("Condiment {0}", i),
                        IsChecked = false
                    });
                }
                Categories.Add(condiments);
            }
        }
    }
    // << radtreeview-how-to-howto-tri-state-mvvm-block_15-cs
}

namespace WpfApplication.SamplesCS.TreeView
{
    public partial class HowToHowtoTriStateMvvm : Window
    {
        public HowToHowtoTriStateMvvm()
        {
            this.InitializeComponent();
        }

    }
    class MainViewModel
    { }

}