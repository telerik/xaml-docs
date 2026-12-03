using Telerik.Windows.Controls;
using System.Windows;
using System.Threading;
using Telerik.Windows.Controls.SplashScreen;

namespace WpfApplication.SamplesCS.SplashScreen
{
    public partial class FeaturesProgressBar : Window
    {
        public FeaturesProgressBar()
        {
            this.InitializeComponent();
        }

        private void Block1Method()
        {
            // >> radsplashscreen-features-progress-bar-block_1-cs
            var dataContext = (SplashScreenDataContext)RadSplashScreenManager.SplashScreenDataContext;
            dataContext.Footer = "Filling Up Loading Bar";

            dataContext.IsIndeterminate = false;
            dataContext.MinValue = 0;
            dataContext.MaxValue = 100;

            RadSplashScreenManager.Show();

            for (int i = 0; i < 100; i++)
            {
                dataContext.ProgressValue = i;
                Thread.Sleep(150);
            }

            RadSplashScreenManager.Close();
            // << radsplashscreen-features-progress-bar-block_1-cs
        }

        private void Block2Method()
        {
            // >> radsplashscreen-features-progress-bar-block_2-cs
            var dataContext = (SplashScreenDataContext)RadSplashScreenManager.SplashScreenDataContext;
            dataContext.IsProgressBarVisible = false;
            // << radsplashscreen-features-progress-bar-block_2-cs
        }

    }
}