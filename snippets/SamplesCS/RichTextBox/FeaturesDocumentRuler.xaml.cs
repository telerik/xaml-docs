using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.RichTextBoxUI;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesDocumentRuler : Window
    {
        public FeaturesDocumentRuler()
        {
            this.InitializeComponent();
        }

        private readonly DocumentRuler documentRuler = new DocumentRuler();

        // >> radrichtextbox-features-document-ruler-block_3-cs
        private void DocumentRuler_Loaded(object sender, RoutedEventArgs e)
        {
            this.documentRuler.CreateVerticalRuler = false;
        }
        // << radrichtextbox-features-document-ruler-block_3-cs

        private sealed class ReadOnlyRulerSample
        {
            private readonly DocumentRuler documentRuler = new DocumentRuler();

        // >> radrichtextbox-features-document-ruler-block_4-cs
        private void DocumentRuler_Loaded(object sender, RoutedEventArgs e)
        {
            this.documentRuler.IsReadOnly = true;
        }
        // << radrichtextbox-features-document-ruler-block_4-cs
        }

    }
}