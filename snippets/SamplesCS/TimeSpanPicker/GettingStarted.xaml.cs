using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.TimeSpanPicker
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> radtimespanpicker-getting-started-block_2-cs
            RadTimeSpanPicker timeSpanPicker = new RadTimeSpanPicker();
            timeSpanPicker.GenerateDefaultComponents = true;
            // << radtimespanpicker-getting-started-block_2-cs
        }

    }
}