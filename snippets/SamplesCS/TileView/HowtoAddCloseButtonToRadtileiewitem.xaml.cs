using System.Collections;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.TileView.HowtoAddCloseButtonToRadtileiewitem;

namespace WpfApplication.SamplesCS.TileView
{
    public partial class HowtoAddCloseButtonToRadtileiewitem : Window
    {
        public HowtoAddCloseButtonToRadtileiewitem()
        {
            this.InitializeComponent();
        }

        // >> radtileview-howto-add-close-button-to-radtileiewitem-block_1-cs
        public class DataItem
        {
            public string Header { get; set; }
            public string Content { get; set; }
        }
        // << radtileview-howto-add-close-button-to-radtileiewitem-block_1-cs







        // >> radtileview-howto-add-close-button-to-radtileiewitem-block_12-cs
        public partial class Example : UserControl
        {
            static Example()
            {
                var deleteBinding = new CommandBinding(TileViewCommandsExtension.Delete, OnDeleteCommandExecute, OnCanDeleteCommandExecute);
                CommandManager.RegisterClassCommandBinding(typeof(RadTileViewItem), deleteBinding);
            }

            private static void OnCanDeleteCommandExecute(object sender, CanExecuteRoutedEventArgs e)
            {
                e.CanExecute = true;
            }

            private static void OnDeleteCommandExecute(object sender, ExecutedRoutedEventArgs e)
            {
                var tileViewItem = sender as RadTileViewItem;
                var tileView = tileViewItem.ParentTileView as RadTileView;
                if (tileViewItem == null || tileView == null) return;

                if (tileView.ItemsSource != null)
                {
                    var dataItem = tileView.ItemContainerGenerator.ItemFromContainer(tileViewItem) as DataItem;

                    // Note: This will change the DataContext's Items collection.
                    var source = tileView.ItemsSource as IList;
                    if (dataItem != null && source != null)
                        source.Remove(dataItem);
                }
                else
                {
                    tileView.Items.Remove(tileViewItem);
                }
            }
        }
        // << radtileview-howto-add-close-button-to-radtileiewitem-block_12-cs

    }
    class WrapperClass2
    {
        // >> radtileview-howto-add-close-button-to-radtileiewitem-block_10-cs
        public partial class Example : UserControl
        {
            static Example()
            {
                var deleteBinding = new CommandBinding(TileViewCommandsExtension.Delete, OnDeleteCommandExecute, OnCanDeleteCommandExecute);
                CommandManager.RegisterClassCommandBinding(typeof(RadTileViewItem), deleteBinding);
            }

            private static void OnCanDeleteCommandExecute(object sender, CanExecuteRoutedEventArgs e)
            {
            }

            private static void OnDeleteCommandExecute(object sender, ExecutedRoutedEventArgs e)
            {
            }

        }
        // << radtileview-howto-add-close-button-to-radtileiewitem-block_10-cs
    }
    // >> radtileview-howto-add-close-button-to-radtileiewitem-block_3-cs
    public class MainViewModel
    {
        public ObservableCollection<DataItem> Items { get; set; }

        public MainViewModel()
        {
            this.Items = new ObservableCollection<DataItem>();

            for (int i = 0; i < 2; i++)
            {
                var dataItem = new DataItem()
                {
                    Header = "Item " + i,
                    Content = "Lorem ipsum dolor sit amet, consectetur adipiscing elit."
                };

                this.Items.Add(dataItem);
            }
        }
    }
    // << radtileview-howto-add-close-button-to-radtileiewitem-block_3-cs

    // >> radtileview-howto-add-close-button-to-radtileiewitem-block_7-cs
    public static class TileViewCommandsExtension
    {
        static TileViewCommandsExtension()
        {
            TileViewCommandsExtension.Delete = new RoutedUICommand("Deletes a tile view item", "Delete", typeof(TileViewCommandsExtension));
        }

        public static RoutedUICommand Delete { get; private set; }
    }
    // << radtileview-howto-add-close-button-to-radtileiewitem-block_7-cs
}