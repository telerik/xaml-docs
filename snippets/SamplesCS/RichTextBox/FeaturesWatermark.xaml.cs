using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesWatermark : Window
    {
        public FeaturesWatermark()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox editor = new RadRichTextBox();

        private void SetWatermarks(Uri uri)
        {
// >> radrichtextbox-features-watermark-block_1-cs
	this.editor.SetWatermark(Telerik.Windows.Documents.Model.PredefinedWatermarkType.Confidential);
// << radrichtextbox-features-watermark-block_1-cs

// >> radrichtextbox-features-watermark-block_2-cs
	WatermarkTextSettings textSettings = new WatermarkTextSettings();
        textSettings.Text = "Purple Watermark";
	textSettings.RotateAngle = 30;
	textSettings.Opacity = 1;
	textSettings.ForegroundColor = Colors.Purple;

	this.editor.SetWatermarkText(textSettings);
// << radrichtextbox-features-watermark-block_2-cs

// >> radrichtextbox-features-watermark-block_3-cs
	WatermarkImageSettings imageSettings = new WatermarkImageSettings();
        imageSettings.UriSource = uri; 
	imageSettings.Size = new Size(500, 665);

	this.editor.SetWatermarkImage(imageSettings);
// << radrichtextbox-features-watermark-block_3-cs
        }

    }
}