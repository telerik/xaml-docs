using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Input;
using Telerik.Windows.Controls.Animation;
using Telerik.Windows.Controls.SplashScreen;

namespace WpfApplication.SamplesCS.SplashScreen
{
    public partial class FeaturesSplashscreenmanager : Window
    {
        public FeaturesSplashscreenmanager()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radsplashscreen-features-splashscreenmanager-block_1-cs
            RadSplashScreenManager.Show();
            // << radsplashscreen-features-splashscreenmanager-block_1-cs
        }

        private void Block2Method()
        {
            // >> radsplashscreen-features-splashscreenmanager-block_2-cs
            RadSplashScreenManager.Close();
            // << radsplashscreen-features-splashscreenmanager-block_2-cs
        }

        private void Block3Method()
        {
            // >> radsplashscreen-features-splashscreenmanager-block_3-cs
            RadSplashScreenManager.StartupPosition = new Point(100, 100);
            RadSplashScreenManager.SplashScreenDataContext = "This is the new data context.";
            RadSplashScreenManager.ShowAnimation = new ScaleAnimation() { MinScale = 0.1, MaxScale = 0.9, Duration = TimeSpan.FromSeconds(2) };
            RadSplashScreenManager.HideAnimation = new ScaleAnimation() { MinScale = 0.9, MaxScale = 0.1, Duration = TimeSpan.FromSeconds(2) };

            if (!RadSplashScreenManager.IsSplashScreenActive)
            {
                RadSplashScreenManager.Show();
            }
            // << radsplashscreen-features-splashscreenmanager-block_3-cs
        }

        private void Block4Method()
        {
            // >> radsplashscreen-features-splashscreenmanager-block_4-cs
            var dataContext = (SplashScreenDataContext)RadSplashScreenManager.SplashScreenDataContext;
            dataContext.ImagePath = "/SplashScreenWPFApplication;component/Images/splash-screen-image.png";
            dataContext.Content = "Loading... 45%";
            dataContext.IsIndeterminate = false;
            dataContext.MinValue = 0;
            dataContext.MaxValue = 100;
            dataContext.ProgressValue = 45;
            dataContext.Footer = "Copyright © 2020, Progress Software Corporation";
            dataContext.MouseCursor = Cursors.Cross;

            if (!RadSplashScreenManager.IsSplashScreenActive)
            {
                RadSplashScreenManager.Show();
            }
            // << radsplashscreen-features-splashscreenmanager-block_4-cs
        }

    }
}