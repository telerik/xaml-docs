using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.DiagramCodeSnippets
{
    public partial class ItemsManipulationRaddiagramsFeaturesEdit : Window
    {
        public ItemsManipulationRaddiagramsFeaturesEdit()
        {
            this.InitializeComponent();
            // >> raddiagram-items-manipulation-raddiagrams-features-edit-block_4-cs
            this.shape.DataContext = new DataItem() { IpAddress = "5.5.5.5" };
            // << raddiagram-items-manipulation-raddiagrams-features-edit-block_4-cs
        }

        // >> raddiagram-items-manipulation-raddiagrams-features-edit-block_3-cs
        public class DataItem : ViewModelBase
        {
            private string ipAddress;
            public string IpAddress
            {
                get { return ipAddress; }
                set
                {
                    ipAddress = value;
                    this.OnPropertyChanged("IpAddress");
                }
            }
        }
        // << raddiagram-items-manipulation-raddiagrams-features-edit-block_3-cs


    }
}