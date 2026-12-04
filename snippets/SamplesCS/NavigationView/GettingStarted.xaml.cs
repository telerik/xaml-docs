using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.NavigationView
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();

            // >> radnavigationview-getting-started-block_4-cs
            this.navigationView.IsPaneOpen = true;
            // << radnavigationview-getting-started-block_4-cs
        }


    }
}