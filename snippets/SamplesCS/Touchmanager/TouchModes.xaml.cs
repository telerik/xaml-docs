using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Input.Touch;

namespace WpfApplication.SamplesCS.Touchmanager
{
    public partial class TouchModes : Window
    {

        public TouchModes()
        {
            this.InitializeComponent();
        }

        private void Block2Wrapper()
        {
            // >> touchmanager-touch-modes-block_2-cs
            TouchManager.SetTouchMode(this.element, TouchMode.HitTestVisible);
            // << touchmanager-touch-modes-block_2-cs
        }

    }
}