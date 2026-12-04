using Telerik.Windows.Controls;
using System.Windows;
using Microsoft.Win32;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.Styles;
using Telerik.Windows.Documents.FormatProviders.Xaml;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesStylesStyleSheets : Window
    {
        public FeaturesStylesStyleSheets()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox editor = new RadRichTextBox();

        private void LoadStylesheet()
        {
        // >> radrichtextbox-features-styles-style-sheets-block_1-cs
        OpenFileDialog ofd = new OpenFileDialog();
        ofd.Filter = "Xaml Files|*.xaml";
    if (ofd.ShowDialog() == true)
    {
        using (var stream = ofd.OpenFile())
        {
            Stylesheet stylesheet = XamlFormatProvider.LoadStylesheet(stream);
        stylesheet.ApplyStylesheetToDocument(this.editor.Document);
        }
    }
// << radrichtextbox-features-styles-style-sheets-block_1-cs
        }

        private void LoadStylesheetFromFile()
        {
// >> radrichtextbox-features-styles-style-sheets-block_3-cs
    OpenFileDialog ofd = new OpenFileDialog();
    ofd.Filter = "Xaml Files|*.xaml";
    if (ofd.ShowDialog() == true)
    {
        using (var stream = ofd.OpenFile())
        {
            Stylesheet stylesheet = XamlFormatProvider.LoadStylesheet(stream);
    stylesheet.ApplyStylesheetToDocument(this.editor.Document);
    }
}
// << radrichtextbox-features-styles-style-sheets-block_3-cs
        }

        private void SaveStylesheet()
        {
// >> radrichtextbox-features-styles-style-sheets-block_5-cs
SaveFileDialog sfd = new SaveFileDialog();
sfd.Filter = @"Xaml Files|\*.xaml";
if (sfd.ShowDialog() == true)
{
    using (var stream = sfd.OpenFile())
    {
        Stylesheet stylesheet = new Stylesheet();
        stylesheet.ExtractStylesheetFromDocument(this.editor.Document);
        XamlFormatProvider.SaveStylesheet(stylesheet, stream);
    }
}
// << radrichtextbox-features-styles-style-sheets-block_5-cs
        }

    }
}