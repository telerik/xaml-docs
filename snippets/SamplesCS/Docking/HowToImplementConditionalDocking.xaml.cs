using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Docking
{
    public partial class HowToImplementConditionalDocking : Window
    {
        public HowToImplementConditionalDocking()
        {
            this.InitializeComponent();
        }

        // >> raddocking-how-to-implement-conditional-docking-block_3-cs
        private void radDocking_PreviewShowCompass(object sender, Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs e)
        {
            e.Compass.IsLeftIndicatorVisible = false;
        }
        // << raddocking-how-to-implement-conditional-docking-block_3-cs

        // >> raddocking-how-to-implement-conditional-docking-block_4-cs
        private void radDocking_PreviewShowCompass1(object sender, Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs e)
        {
            e.Compass.IsLeftIndicatorVisible = false;
            e.Compass.IsTopIndicatorVisible = false;
        }
        // << raddocking-how-to-implement-conditional-docking-block_4-cs

        // >> raddocking-how-to-implement-conditional-docking-block_5-cs
        private void radDocking_PreviewShowCompass2(object sender, Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs e)
        {
            e.Compass.IsLeftIndicatorVisible = false;
            e.Compass.IsTopIndicatorVisible = false;
            e.Compass.IsRightIndicatorVisible = false;
        }
        // << raddocking-how-to-implement-conditional-docking-block_5-cs

        // >> raddocking-how-to-implement-conditional-docking-block_6-cs
        private void radDocking_PreviewShowCompass3(object sender, Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs e)
        {
            e.Compass.IsLeftIndicatorVisible = false;
            e.Compass.IsTopIndicatorVisible = false;
            e.Compass.IsRightIndicatorVisible = false;
            e.Compass.IsBottomIndicatorVisible = false;
        }
        // << raddocking-how-to-implement-conditional-docking-block_6-cs

        // >> raddocking-how-to-implement-conditional-docking-block_7-cs
        private void radDocking_PreviewShowCompass4(object sender, Telerik.Windows.Controls.Docking.PreviewShowCompassEventArgs e)
        {
            e.Compass.IsLeftIndicatorVisible = false;
            e.Compass.IsTopIndicatorVisible = false;
            e.Compass.IsRightIndicatorVisible = false;
            e.Compass.IsBottomIndicatorVisible = false;
            e.Compass.IsCenterIndicatorVisible = false;
        }
        // << raddocking-how-to-implement-conditional-docking-block_7-cs
    }
}