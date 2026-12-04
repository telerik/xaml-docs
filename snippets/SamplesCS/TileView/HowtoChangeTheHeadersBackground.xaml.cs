using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using System.Collections.ObjectModel;

namespace WpfApplication.SamplesCS.TileView
{
    public partial class HowtoChangeTheHeadersBackground : Window
    {
        public HowtoChangeTheHeadersBackground()
        {
            this.InitializeComponent();

            // >> radtileview-howto-change-the-headers-background-block_10-cs
            this.DataContext = new MainViewModel();
            // << radtileview-howto-change-the-headers-background-block_10-cs
        }

        // >> radtileview-howto-change-the-headers-background-block_6-cs
        public class ItemViewModel : ViewModelBase
        {
            private readonly SolidColorBrush maximizedHeaderBackground;
            private readonly SolidColorBrush minimizedHeaderBackground;
            private readonly SolidColorBrush restoredHeaderBackground;
            private SolidColorBrush headerColor;
            private TileViewItemState currentState = TileViewItemState.Minimized;

            public ItemViewModel(SolidColorBrush maximizedHeaderBackground, SolidColorBrush restoredHeaderBackground, SolidColorBrush minimizedHeaderBackground)
            {
                this.maximizedHeaderBackground = maximizedHeaderBackground;
                this.restoredHeaderBackground = restoredHeaderBackground;
                this.minimizedHeaderBackground = minimizedHeaderBackground;

                this.SetColor();
            }

            public string Header { get; set; }

            public SolidColorBrush HeaderColor
            {
                get
                {
                    return this.headerColor;
                }
                set
                {
                    if (this.headerColor != value)
                    {
                        this.headerColor = value;
                        this.OnPropertyChanged("HeaderColor");
                    }
                }
            }

            public TileViewItemState CurrentState
            {
                get
                {
                    return this.currentState;
                }
                set
                {
                    if (this.currentState != value)
                    {
                        this.currentState = value;
                        this.OnPropertyChanged("CurrentState");
                        this.SetColor();
                    }
                }
            }

            private void SetColor()
            {
                if (this.CurrentState == TileViewItemState.Maximized)
                {
                    this.HeaderColor = this.maximizedHeaderBackground;
                }
                else if (this.CurrentState == TileViewItemState.Minimized)
                {
                    this.HeaderColor = this.minimizedHeaderBackground;
                }
                else if (this.CurrentState == TileViewItemState.Restored)
                {
                    this.HeaderColor = this.restoredHeaderBackground;
                }
            }
        }
        // << radtileview-howto-change-the-headers-background-block_6-cs

        // >> radtileview-howto-change-the-headers-background-block_8-cs
        public class MainViewModel
        {
            public MainViewModel()
            {
                this.Items = new ObservableCollection<ItemViewModel>();
                this.GenerateItems();
            }

            public ObservableCollection<ItemViewModel> Items { get; set; }

            private void GenerateItems()
            {
                var blue = new SolidColorBrush(Colors.Blue);
                var green = new SolidColorBrush(Colors.Green);
                var purple = new SolidColorBrush(Colors.Purple);

                this.Items.Add(new ItemViewModel(blue, green, purple)
                {
                    Header = "Item 1",
                    CurrentState = TileViewItemState.Maximized,
                });
                this.Items.Add(new ItemViewModel(blue, green, purple)
                {
                    Header = "Item 2",
                });
                this.Items.Add(new ItemViewModel(blue, green, purple)
                {
                    Header = "Item 3",
                });
                this.Items.Add(new ItemViewModel(blue, green, purple)
                {
                    Header = "Item 4",
                });
                this.Items.Add(new ItemViewModel(blue, green, purple)
                {
                    Header = "Item 5",
                });
            }
        }
        // << radtileview-howto-change-the-headers-background-block_8-cs


    }
}