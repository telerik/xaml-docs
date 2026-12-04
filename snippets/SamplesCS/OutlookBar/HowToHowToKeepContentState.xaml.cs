using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.OutlookBar
{
    public partial class HowToHowToKeepContentState : Window
    {
        RadOutlookBar outlookBar;
        public HowToHowToKeepContentState()
        {
            this.InitializeComponent();
            // >> radoutlookbar-how-to-how-to-keep-content-state-block_2-cs
            this.outlookBar.IsContentPreserved = true;
            // << radoutlookbar-how-to-how-to-keep-content-state-block_2-cs
        }



    }
}