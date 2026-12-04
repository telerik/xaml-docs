using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.Animation;

namespace WpfApplication.SamplesCS.SplashScreen
{
    public partial class FeaturesAnimations : Window
    {
        public FeaturesAnimations()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radsplashscreen-features-animations-block_1-cs
            RadSplashScreenManager.ShowAnimation = new ScaleAnimation() { MinScale = 0.1, MaxScale = 0.9, Duration = TimeSpan.FromSeconds(2) };
            RadSplashScreenManager.HideAnimation = new ScaleAnimation() { MinScale = 0.9, MaxScale = 0.1, Duration = TimeSpan.FromSeconds(2) };

            if (!RadSplashScreenManager.IsSplashScreenActive)
            {
                RadSplashScreenManager.Show();
            }
            // << radsplashscreen-features-animations-block_1-cs
        }

        private void Block2Method()
        {
            // >> radsplashscreen-features-animations-block_2-cs
            RadSplashScreenManager.ShowAnimation = null;
            RadSplashScreenManager.HideAnimation = null;

            if (!RadSplashScreenManager.IsSplashScreenActive)
            {
                RadSplashScreenManager.Show();
            }
            // << radsplashscreen-features-animations-block_2-cs
        }

        private void Block3Method()
        {
            // >> radsplashscreen-features-animations-block_3-cs
            RadSplashScreenManager.ShowAnimation = new FadeAnimation { SpeedRatio = 0.2d };
            RadSplashScreenManager.HideAnimation = new FadeAnimation { SpeedRatio = 0.8d };

            if (!RadSplashScreenManager.IsSplashScreenActive)
            {
                RadSplashScreenManager.Show();
            }
            // << radsplashscreen-features-animations-block_3-cs
        }

    }
}