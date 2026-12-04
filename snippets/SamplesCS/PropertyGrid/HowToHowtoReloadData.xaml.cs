using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.PropertyGrid
{
    public partial class HowToHowtoReloadData : Window
    {
        RadPropertyGrid radPropertyGrid;
        public HowToHowtoReloadData()
        {
            this.InitializeComponent();

            // >> radpropertygrid-how-to-howto-reload-data-block_1-cs
            this.radPropertyGrid.ReloadData();
            // << radpropertygrid-how-to-howto-reload-data-block_1-cs
        }


    }
}