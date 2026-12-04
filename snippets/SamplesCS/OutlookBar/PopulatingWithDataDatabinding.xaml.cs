using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.OutlookBar
{
    public partial class PopulatingWithDataDatabinding : Window
    {

        public PopulatingWithDataDatabinding()
        {
            this.InitializeComponent();
            // >> radoutlookbar-populating-with-data-databinding-block_4-cs
            this.radOutlookBar.DataContext = new MailMenuViewModel();
            // << radoutlookbar-populating-with-data-databinding-block_4-cs
        }

        // >> radoutlookbar-populating-with-data-databinding-block_2-cs
        public class MenuItem
        {
            public string Header { get; set; }
            public string Content { get; set; }
            public string ImageSourcePath { get; set; }
        }
        // << radoutlookbar-populating-with-data-databinding-block_2-cs

        // >> radoutlookbar-populating-with-data-databinding-block_3-cs
        public class MailMenuViewModel : ViewModelBase
        {
            public ObservableCollection<MenuItem> MenuItems { get; set; }

            private MenuItem selectedItem;
            public MenuItem SelectedItem
            {
                get { return this.selectedItem; }
                set
                {
                    if (this.selectedItem != value)
                    {
                        this.selectedItem = value;
                        this.OnPropertyChanged("SelectedItem");
                    }
                }
            }

            public MailMenuViewModel()
            {
                this.MenuItems = new ObservableCollection<MenuItem>();
                this.MenuItems.Add(new MenuItem() { Content = "Mails content", Header = "Mail", ImageSourcePath = "/images/mailBig.png" });
                this.MenuItems.Add(new MenuItem() { Content = "Contacts content", Header = "Contacts", ImageSourcePath = "/images/contactsBig.png" });
                this.MenuItems.Add(new MenuItem() { Content = "Calendar content", Header = "Calendar", ImageSourcePath = "/images/calendarBig.png" });

                this.selectedItem = this.MenuItems[0];
            }
        }
        // << radoutlookbar-populating-with-data-databinding-block_3-cs



    }
}