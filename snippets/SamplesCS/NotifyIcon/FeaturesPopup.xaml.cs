using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.NotifyIcon
{
    public partial class FeaturesPopup : Window
    {
        public FeaturesPopup()
        {
            this.InitializeComponent();
        }

        private void Block5Method()
        {
            // >> radnotifyicon-features-popup-block_5-cs

            this.icon.ShowPopup();
            // << radnotifyicon-features-popup-block_5-cs
        }

        private void Block6Method()
        {
            // >> radnotifyicon-features-popup-block_6-cs

            this.icon.HidePopup();
            // << radnotifyicon-features-popup-block_6-cs
        }

        private void Block8Method()
        {
            // >> radnotifyicon-features-popup-block_8-cs
            var isOpen = this.icon.IsPopupOpen;
            // << radnotifyicon-features-popup-block_8-cs
        }

    }
}