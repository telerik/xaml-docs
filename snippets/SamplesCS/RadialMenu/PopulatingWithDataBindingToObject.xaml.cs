using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Media;

namespace WpfApplication.SamplesCS.RadialMenu
{
    public partial class PopulatingWithDataBindingToObject : Window
    {
        public PopulatingWithDataBindingToObject()
        {
            this.InitializeComponent();
        }

        // >> radradialmenu-populating-with-data-binding-to-object-block_1-cs
        public class CustomMenuItem : IRadialMenuItem
        {
            public bool CanUserSelect { get; set; }
            public System.Windows.Input.ICommand Command { get; set; }
            public object CommandParameter { get; set; }
            public System.Windows.UIElement CommandTarget { get; set; }
            public Brush ContentSectorBackground { get; set; }
            public string GroupName { get; set; }
            public object Header { get; set; }
            public object IconContent { get; set; }
            public bool IsSelected { get; set; }
            public IEnumerable<IRadialMenuItem> ItemsSource { get; set; }
            public object ToolTipContent { get; set; }
        }
        // << radradialmenu-populating-with-data-binding-to-object-block_1-cs

        // >> radradialmenu-populating-with-data-binding-to-object-block_2-cs
        public class ViewModel : ViewModelBase
        {
            public ObservableCollection<CustomMenuItem> MenuItems { get; set; }

            public ViewModel()
            {
                this.MenuItems = this.GetMenuItems();
            }

            private ObservableCollection<CustomMenuItem> GetMenuItems()
            {
                var collection = new ObservableCollection<CustomMenuItem>();

                var fileItem = new CustomMenuItem { Header = "File" };
                collection.Add(fileItem);

                var uploadItem = new CustomMenuItem { Header = "Upload" };
                collection.Add(uploadItem);

                var mailItem = new CustomMenuItem { Header = "Mail" };
                mailItem.ItemsSource = new ObservableCollection<CustomMenuItem>
                {
                    new CustomMenuItem { Header = "Inbox" },
                    new CustomMenuItem { Header = "Drafts" },
                    new CustomMenuItem { Header = "Sent" },
                    new CustomMenuItem { Header = "Deleted" }
                };
                collection.Add(mailItem);

                var favoritesItem = new CustomMenuItem { Header = "Favorites" };
                collection.Add(favoritesItem);

                return collection;
            }
        }
        // << radradialmenu-populating-with-data-binding-to-object-block_2-cs

    }
}