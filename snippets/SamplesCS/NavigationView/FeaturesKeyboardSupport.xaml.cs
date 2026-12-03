using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Input;

namespace WpfApplication.SamplesCS.NavigationView
{
    public partial class FeaturesKeyboardSupport : Window
    {
        public FeaturesKeyboardSupport()
        {
            this.InitializeComponent();
        }

        // >> radnavigationview-features-keyboard-support-block_1-cs
        public class CustomNavigationView : RadNavigationView
        {
            protected override bool HandleKeyDown(Key key)
            {
                if (key == Key.Escape)
                {
                    return false;
                }

                return base.HandleKeyDown(key);
            }
        }
        // << radnavigationview-features-keyboard-support-block_1-cs

    }
}