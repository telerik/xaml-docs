using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Documents.Layout;
using Telerik.Windows.Documents.Model;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesFonts : Window
    {
        public FeaturesFonts()
        {
            this.InitializeComponent();
        }

        private void SetFontFamily()
        {
        // >> radrichtextbox-features-fonts-block_1-cs

        Span span = new Span();
        span.FontFamily = new FontFamily("Arial");
        // << radrichtextbox-features-fonts-block_1-cs
        }

        private void WorkWithRegisteredFonts()
        {
        // >> radrichtextbox-features-fonts-block_3-cs

        FontFamily fontFamily = new FontFamily("Arial");
    if (FontManager.HasRegisteredFontFamily(fontFamily))
    {
        Span span = new Span();
        span.FontFamily = fontFamily;
    }
// << radrichtextbox-features-fonts-block_3-cs

// >> radrichtextbox-features-fonts-block_5-cs

    RegisteredFonts registeredFonts = FontManager.GetRegisteredFonts();
// << radrichtextbox-features-fonts-block_5-cs

        // >> radrichtextbox-features-fonts-block_7-cs

    FontManager.RegisterFont(new FontFamily("Helvetica"));
// << radrichtextbox-features-fonts-block_7-cs

// >> radrichtextbox-features-fonts-block_9-cs

    FontManager.UnregisterFont(new FontFamily("Helvetica"));
// << radrichtextbox-features-fonts-block_9-cs

        }
    }
}