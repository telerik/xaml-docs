using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.RadWindowCode
{
    public partial class HowToChangeTheDefaultTheme : Window
    {
        public HowToChangeTheDefaultTheme()
        {
            this.InitializeComponent();
        }

        void ShowThemedWindow()
        {
            // >> radwindow-how-to-change-the-default-theme-block_2-cs
            var window = new RadWindow()
            {
                Width = 300,
                Height = 300
            };
            window.Show();
            // << radwindow-how-to-change-the-default-theme-block_2-cs
        }

        void ShowWindowWithStyleManagerTheme()
        {
            // >> radwindow-how-to-change-the-default-theme-block_6-cs
            var window = new RadWindow()
            {
                Width = 300,
                Height = 300
            };
            StyleManager.SetTheme(window, new Window8Theme());

            window.Show();
            // << radwindow-how-to-change-the-default-theme-block_6-cs
        }

        void SetApplicationTheme()
        {
            // >> radwindow-how-to-change-the-default-theme-block_8-cs
            StyleManager.ApplicationTheme = new Window8Theme();
            InitializeComponent();
            // << radwindow-how-to-change-the-default-theme-block_8-cs
        }

    }
    class Window8Theme : Theme
    { }

}