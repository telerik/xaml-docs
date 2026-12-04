using Telerik.Windows.Controls;
using System.Windows;
using System.Threading;
using Telerik.Windows.Controls.SplashScreen;
using RadSplashScreenTest;

namespace WpfApplication.SamplesCS.SplashScreen
{
    public partial class GettingStarted : Window
    {
        public GettingStarted()
        {
            this.InitializeComponent();
        }

        // >> radsplashscreen-getting-started-block_1-cs
        public partial class App : Application
        {
            protected override void OnStartup(StartupEventArgs e)
            {
                var dataContext = (SplashScreenDataContext)RadSplashScreenManager.SplashScreenDataContext;
                dataContext.ImagePath = "/SplashScreenWPFApplication;component/Images/splashscreen-for-wpf-image.png";
                dataContext.Content = "Loading Application";
                dataContext.Footer = "This is the footer.";

                RadSplashScreenManager.Show();

                Thread.Sleep(7000);

                RadSplashScreenManager.Close();

                base.OnStartup(e);
            }
        }
        // << radsplashscreen-getting-started-block_1-cs

        // >> radsplashscreen-getting-started-block_3-cs
        public class MyUserControlViewModel
        {
            public string Text { get; set; }
            public double Width { get; set; }
            public double Height { get; set; }
        }
        // << radsplashscreen-getting-started-block_3-cs

        private void Block4Method()
        {
            // >> radsplashscreen-getting-started-block_4-cs
            RadSplashScreenManager.SplashScreenDataContext = new MyUserControlViewModel() { Text = "Loading applicaiton...", Width = 150, Height = 150 };
            RadSplashScreenManager.Show<MyUserControl>();
            // << radsplashscreen-getting-started-block_4-cs
        }

    }
}