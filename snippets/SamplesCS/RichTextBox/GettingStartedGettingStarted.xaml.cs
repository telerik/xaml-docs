using Telerik.Windows.Controls;
using System.Windows;
using System.ComponentModel;
using Telerik.Windows.Documents.Model;
using System.IO;
using System;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class GettingStartedGettingStarted : Window
    {
        public GettingStartedGettingStarted()
        {
            this.InitializeComponent();

            // >> radrichtextbox-getting-started-getting-started-block_5-cs
            RadDocument document;
            Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider provider = new Telerik.Windows.Documents.FormatProviders.OpenXml.Docx.DocxFormatProvider();

            using (Stream stream = Application.GetResourceStream(GetResourceUri("sampleDocument.docx")).Stream)
            {
                document = provider.Import(stream);
            }
            this.radRichTextBox.Document = document;
            // << radrichtextbox-getting-started-getting-started-block_5-cs

            // >> radrichtextbox-getting-started-getting-started-block_7-cs
            RadDocumentEditor documentEditor = new RadDocumentEditor(document);
            // << radrichtextbox-getting-started-getting-started-block_7-cs
        }

        public Uri GetResourceUri(string docPath)
        {
            throw new NotImplementedException();
        }
    }

    // >> radrichtextbox-getting-started-getting-started-block_2-cs
    public class ExampleDataContext : INotifyPropertyChanged
    {
        private string xamlData;

        public string XamlData
        {
            get
            {
                return this.xamlData;
            }
            set
            {
                if (value != this.xamlData)
                {
                    this.xamlData = value;
                    OnPropertyChanged("XamlData");
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
    // << radrichtextbox-getting-started-getting-started-block_2-cs
}