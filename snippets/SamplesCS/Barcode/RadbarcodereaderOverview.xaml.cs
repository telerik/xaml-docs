using Telerik.Windows.Controls;
using System;
using System.Windows;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.Barcode;

namespace WpfApplication.SamplesCS.Barcode
{
    public partial class RadbarcodereaderOverview : Window
    {
        public RadbarcodereaderOverview()
        {
            this.InitializeComponent();
            // >> radbarcode-radbarcodereader-overview-example_3_decoding_an_image_with_the_barcodedecoder-cs
            BarcodeDecoder decoder = new BarcodeDecoder();
            decoder.DecodeTypes = BarcodeType.HeightModulated1D | BarcodeType.TwoDimensional;
            // << radbarcode-radbarcodereader-overview-example_3_decoding_an_image_with_the_barcodedecoder-cs
        }

        // >> radbarcode-radbarcodereader-overview-example_2_decoding_an_image_with_the_barcodedecoder-cs
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var imageUri = new Uri("../../barcode.jpg", UriKind.Relative);
            var imageSource = new BitmapImage(imageUri);
            BarcodeDecoder decoder = new BarcodeDecoder();
            decoder.ImageSource = imageSource;
            decoder.DecodingComplete += new EventHandler<DecodingEventArgs>(this.OnDecodingComplete);
            decoder.StartDecoding();
        }

        private void OnDecodingComplete(object sender, DecodingEventArgs e)
        {
            string decodeResult;

            if (string.IsNullOrEmpty(e.ErrorMessage))
            {
                decodeResult = string.Format("Code Type: {0}\nResult: {1}", e.CodeType, e.Result);
            }
            else
            {
                decodeResult = e.ErrorMessage;
            }
        }
        // << radbarcode-radbarcodereader-overview-example_2_decoding_an_image_with_the_barcodedecoder-cs
        /*

        */
    }
}