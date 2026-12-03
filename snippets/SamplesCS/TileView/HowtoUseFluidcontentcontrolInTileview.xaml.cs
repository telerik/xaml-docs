using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Telerik.Windows.Controls;
using static WpfApplication.SamplesCS.TileView.HowtoUseFluidcontentcontrolInTileview;

namespace WpfApplication.SamplesCS.TileView
{
    public partial class HowtoUseFluidcontentcontrolInTileview : Window
    {
        public HowtoUseFluidcontentcontrolInTileview()
        {
            this.InitializeComponent();
        }




        // >> radtileview-howto-use-fluidcontentcontrol-in-tileview-block_5-cs
        public void SetTileViewItemsSource()
        {
            this.radTileView.ItemsSource = TileInfo.GenerateItems();
        }
        // << radtileview-howto-use-fluidcontentcontrol-in-tileview-block_5-cs

    }
    // >> radtileview-howto-use-fluidcontentcontrol-in-tileview-block_1-cs
    public class TileInfo : ViewModelBase
    {
        private ContentState _contentState;

        public string Header { get; set; }
        public Uri SmallImage { get; set; }
        public Uri Image { get; set; }
        public Uri LargeImage { get; set; }

        public ContentState ContentState
        {
            get { return this._contentState; }
            set
            {
                this._contentState = value;
                OnPropertyChanged("ContentState");
            }
        }

        public TileInfo()
        {
            this.SmallImage = new Uri("Images/SmallImage.png", UriKind.Relative);
            this.Image = new Uri("Images/Image.png", UriKind.Relative);
            this.LargeImage = new Uri("Images/LargeImage.png", UriKind.Relative);
        }

        public static IList<object> GenerateItems()
        {
            var result = new ObservableCollection<object>();
            foreach (var num in Enumerable.Range(1, 12))
            {
                result.Add(new TileInfo() { Header = String.Format("Item {0}", num) });
            }
            return result;
        }
    }

    public enum ContentState
    {
        SmallContent = 1,
        NormalContent = 0,
        LargeContent = 2
    }
    // << radtileview-howto-use-fluidcontentcontrol-in-tileview-block_1-cs

    // >> radtileview-howto-use-fluidcontentcontrol-in-tileview-block_3-cs
    public class FluidContentStateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            var contentState = (ContentState)value;
            switch (contentState)
            {
                case ContentState.SmallContent:
                    return FluidContentControlState.Small;
                case ContentState.NormalContent:
                    return FluidContentControlState.Normal;
                case ContentState.LargeContent:
                    return FluidContentControlState.Large;
                default:
                    return FluidContentControlState.Normal;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            var fluidState = (FluidContentControlState)value;
            switch (fluidState)
            {
                case FluidContentControlState.Small:
                    return ContentState.SmallContent;
                case FluidContentControlState.Normal:
                    return ContentState.NormalContent;
                case FluidContentControlState.Large:
                    return ContentState.LargeContent;
                default:
                    return ContentState.NormalContent;
            }
        }
    }
    // << radtileview-howto-use-fluidcontentcontrol-in-tileview-block_3-cs
    // >> radtileview-howto-use-fluidcontentcontrol-in-tileview-block_2-cs
    public class TileStateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            var contentState = (ContentState)value;
            switch (contentState)
            {
                case ContentState.SmallContent:
                    return TileViewItemState.Minimized;
                case ContentState.NormalContent:
                    return TileViewItemState.Restored;
                case ContentState.LargeContent:
                    return TileViewItemState.Maximized;
                default:
                    return TileViewItemState.Restored;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            var tileState = (TileViewItemState)value;
            switch (tileState)
            {
                case TileViewItemState.Minimized:
                    return ContentState.SmallContent;
                case TileViewItemState.Restored:
                    return ContentState.NormalContent;
                case TileViewItemState.Maximized:
                    return ContentState.LargeContent;
                default:
                    return ContentState.NormalContent;
            }
        }
    }
    // << radtileview-howto-use-fluidcontentcontrol-in-tileview-block_2-cs
}