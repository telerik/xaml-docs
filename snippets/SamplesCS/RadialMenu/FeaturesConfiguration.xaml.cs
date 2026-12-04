using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadialMenu
{
    public partial class FeaturesConfiguration : Window
    {
        public FeaturesConfiguration()
        {
            this.InitializeComponent();
        }

        private void SetAnimationSpeedFactor()
        {
            // >> radradialmenu-features-configuration-block_5-cs
            RadRadialMenu.AnimationSpeedFactor = 1.2d;
            // << radradialmenu-features-configuration-block_5-cs
        }

    }
}