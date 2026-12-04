using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Input.Touch;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.GridView
{
    public partial class HowToTouchEventCelltemplate : Window
    {
        public HowToTouchEventCelltemplate()
        {
            this.InitializeComponent();
            // >> radgridview-how-to-touch-event-celltemplate-block_2-cs
            var someButton = new Button();
            TouchManager.SetTouchMode(someButton, TouchMode.None);
            // << radgridview-how-to-touch-event-celltemplate-block_2-cs
        }
    }
}