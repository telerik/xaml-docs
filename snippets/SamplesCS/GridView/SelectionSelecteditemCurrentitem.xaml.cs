using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class SelectionSelecteditemCurrentitem : Window
    {
        public SelectionSelecteditemCurrentitem()
        {
            this.InitializeComponent();
        }

        // >> radgridview-selection-selecteditem-currentitem-example_2_the_viewmodel_s_selecteditem_property-cs
        public class MainViewModel : ViewModelBase
        {
            private object selectedItem;

            public object SelectedItem
            {
                get { return this.selectedItem; }
                set
                {
                    if (value != this.selectedItem)
                    {
                        this.selectedItem = value;
                        this.OnPropertyChanged("SelectedItem");
                    }
                }
            }
        }
        // << radgridview-selection-selecteditem-currentitem-example_2_the_viewmodel_s_selecteditem_property-cs
    }
}