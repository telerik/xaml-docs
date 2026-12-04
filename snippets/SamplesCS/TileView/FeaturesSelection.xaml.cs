using Telerik.Windows.Controls;
using System.Windows;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TileView
{
    public partial class FeaturesSelection : Window
    {
        public FeaturesSelection()
        {
            this.InitializeComponent();


            void Wrapper()
            {
                // >> radtileview-features-selection-block_5-cs
                // Getting the selection
                object selectedItem = this.radTileView.SelectedItems[0];

                // Setting the selection. Selecting the first item in the Items collection of the control
                this.radTileView.SelectedItems.Add(this.radTileView.Items[0]);
                // << radtileview-features-selection-block_5-cs
            }

        }
        void Wrapper22()
        {
            // >> radtileview-features-selection-block_3-cs
            // Getting the selection
            object selectedItem = this.radTileView.SelectedItem;

            // Setting the selection. Selecting the first item in the Items collection of the control
            this.radTileView.SelectedItem = this.radTileView.Items[0];
            // << radtileview-features-selection-block_3-cs
        }
        // >> radtileview-features-selection-block_9-xaml

        public void SetWindowDataContext()
        {
            InitializeComponent();
            this.DataContext = new MainViewModel();
        }

        //<< radtileview-features-selection-block_9-xaml


        // >> radtileview-features-selection-block_7-cs
        public class MainViewModel : ViewModelBase
        {
            private TileInfo selectedItem;
            public TileInfo SelectedItem
            {
                get { return selectedItem; }
                set
                {
                    if (this.selectedItem != value)
                    {
                        this.selectedItem = value;
                        this.OnPropertyChanged("SelectedItem");
                    }
                }
            }

            public ObservableCollection<TileInfo> Tiles { get; set; }

            public MainViewModel()
            {
                this.Tiles = new ObservableCollection<TileInfo>();
                for (int i = 0; i < 6; i++)
                {
                    this.Tiles.Add(new TileInfo() { Header = "Tile " + i, Content = "Tile Content " + i });
                }

                this.SelectedItem = this.Tiles[0];
            }
        }

        public class TileInfo
        {
            public string Header { get; set; }
            public string Content { get; set; }
        }
        // << radtileview-features-selection-block_7-cs

    }
}