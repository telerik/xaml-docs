using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace WpfApplication.SamplesCS.Menu
{
    public partial class FeaturesIcons : Window
    {
        public FeaturesIcons()
        {
            this.InitializeComponent();
        }

        // >> radmenu-features-icons-block_2-cs
        public class MenuItem
        {
            //...

            public Uri IconUrl
            {
                get;
                set;
            }

            public Image Icon
            {
                get
                {
                    return new Image()
                    {
                        Source = new BitmapImage(this.IconUrl)
                    };
                }
            }

            //...
        }
        // << radmenu-features-icons-block_2-cs

    }
}