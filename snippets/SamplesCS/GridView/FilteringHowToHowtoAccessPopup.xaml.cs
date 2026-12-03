using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Controls.Primitives;
using Telerik.Windows.Controls.GridView;
using System.Linq;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class FilteringHowToHowtoAccessPopup : Window
    {
        private RadGridView myGrid;
        private RadGridView clubsGrid;

        public FilteringHowToHowtoAccessPopup()
        {
            this.InitializeComponent();
        }

        // >> radgridview-filtering-how-to-howto-access-popup-block_1-cs
        private void grid_Loaded_1(object sender, RoutedEventArgs e)
        {
            this.Dispatcher.BeginInvoke(new Action(() => this.FindPopups()));
        }

        private void FindPopups()
        {
            foreach (var headerCell in this.myGrid.ChildrenOfType<GridViewHeaderCell>())
            {
                var popUp = headerCell.ChildrenOfType<Popup>().FirstOrDefault();

                // do any modification on the Popup itself
            }
        }
        // << radgridview-filtering-how-to-howto-access-popup-block_1-cs

        // >> radgridview-filtering-how-to-howto-access-popup-block_2-cs
        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            clubsGrid.ChildrenOfType<FilteringDropDown>().First().IsDropDownOpen = true;
        }
        // << radgridview-filtering-how-to-howto-access-popup-block_2-cs
    }
}