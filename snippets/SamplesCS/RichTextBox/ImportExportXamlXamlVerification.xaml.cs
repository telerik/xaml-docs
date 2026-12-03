using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using Telerik.Windows.Documents.FormatProviders.Xaml;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImportExportXamlXamlVerification : Window
    {
        public ImportExportXamlXamlVerification()
        {
            this.InitializeComponent();
        }

        private void SkipValidation()
        {
        // >> radrichtextbox-import-export-xaml-xaml-verification-block_1-cs
        XamlFormatProvider provider = new XamlFormatProvider();
        provider.ImportSettings.PreProcessingXaml += (s, args) => { 
    
        args.SkipXamlValidation = true;
    };
    // << radrichtextbox-import-export-xaml-xaml-verification-block_1-cs
        }

        private void AllowAssemblies()
        {
    // >> radrichtextbox-import-export-xaml-xaml-verification-block_2-cs
    XamlFormatProvider provider = new XamlFormatProvider();
    provider.ImportSettings.AllowedAssemblies.Add("MyAssemblyName");
	provider.ImportSettings.AllowedAssemblies.Add("PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
	provider.ImportSettings.AllowedAssemblies.Add("PresentationCore, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35");
// << radrichtextbox-import-export-xaml-xaml-verification-block_2-cs
        }

        private void SetAssemblyToken()
        {
// >> radrichtextbox-import-export-xaml-xaml-verification-block_3-cs
	XamlFormatProvider provider = new XamlFormatProvider();
    provider.ImportSettings.AllowedAssemblies.Add("PresentationFramework");
    provider.ImportSettings.AssembliesTokens["PresentationFramework"] = "31bf3856ad364e35";
// << radrichtextbox-import-export-xaml-xaml-verification-block_3-cs
        }

        private void AllowTypes()
        {
// >> radrichtextbox-import-export-xaml-xaml-verification-block_4-cs
	XamlFormatProvider provider = new XamlFormatProvider();
    provider.ImportSettings.AllowedTypes.Add(typeof(System.Windows.Controls.Label));
	provider.ImportSettings.AllowedTypes.Add(typeof(ScaleTransform));
	provider.ImportSettings.AllowedTypes.Add(typeof(NullExtension));
// << radrichtextbox-import-export-xaml-xaml-verification-block_4-cs
        }

    }
}