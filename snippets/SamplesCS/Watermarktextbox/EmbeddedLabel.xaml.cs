using Telerik.Windows.Controls;
using System.Windows;

namespace WpfApplication.SamplesCS.Watermarktextbox
{
    public partial class EmbeddedLabel : Window
    {
        public EmbeddedLabel()
        {
            this.InitializeComponent();
        }

        private RadWatermarkTextBox watermarkTextBox = new RadWatermarkTextBox();

        void CheckLabelFloated()
        {
            // >> radwatermarktextbox-embedded-label-block_3-cs
            bool isLabelFloated = this.watermarkTextBox.IsLabelFloated;
            // << radwatermarktextbox-embedded-label-block_3-cs
        }

    }
}