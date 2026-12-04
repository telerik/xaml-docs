using System;
using System.Net;
using System.Security;
using System.Threading.Tasks;
using System.Windows;
using Telerik.Documents.TextRepresentation;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.FixedDocumentViewersUI;
using Telerik.Windows.Controls.FixedDocumentViewersUI.AIProviders;

namespace WpfApplication.SamplesCS.PdfViewer
{
    public partial class AiSummarization : Window
    {
        RadPdfViewerNavigationPane pdfViewerNavigationPanel;
        private SecureString secureKey;
        private string endpoint;
        private string model;

        public AiSummarization()
        {
            this.InitializeComponent();
            var aiSummaryProvider = this.navigationPane.ViewModel.SummaryProvider;
            // >> radpdfviewer-ai-summarization-block_4-cs
            // set the aiSummaryProvider beforehand
            this.pdfViewerNavigationPanel.ViewModel.SummaryProvider = aiSummaryProvider;
            // << radpdfviewer-ai-summarization-block_4-cs

            // >> radpdfviewer-ai-summarization-block_5-cs
            string key = "your-azure-openai-key";
            SecureString secureKey = new SecureString();
            foreach (char c in key)
            {
                secureKey.AppendChar(c);
            }

            string endpoint = "https://your-resource-name.openai.azure.com/";
            string model = "model-name"; //ex: "gpt-4o-mini"

            var azureOpenAIprovider = new Telerik.Windows.Controls.FixedDocumentViewersUI.AIProviders.AzureOpenAISummaryProvider(secureKey, endpoint, model);
            this.navigationPane.ViewModel.SummaryProvider = azureOpenAIprovider;
            // << radpdfviewer-ai-summarization-block_5-cs





            // >> radpdfviewer-ai-summarization-block_8-cs
            var textDoc = this.pdfViewer.Document.ToSimpleTextDocument(null);
            var summaryProvider = this.navigationPane.ViewModel.SummaryProvider;
            Task.Run(() =>
            {
                string summary = summaryProvider.GetSummary(textDoc);

                // this is required only if you want to update the WPF UI with the result
                Application.Current.Dispatcher.Invoke(() =>
                {
                    // update the UI if needed
                });
            });
            // << radpdfviewer-ai-summarization-block_8-cs
        }
        void Test323()
        {
            // >> radpdfviewer-ai-summarization-block_7-cs
            string endpoint = "localhost server"; //ex: "http://localhost:11434/"
            string model = "model-name"; //ex: "llama3"

            var ollamaProvider = new Telerik.Windows.Controls.FixedDocumentViewersUI.AIProviders.LlamaSummaryProvider(endpoint, model);
            this.navigationPane.ViewModel.SummaryProvider = ollamaProvider;
            // << radpdfviewer-ai-summarization-block_7-cs
        }
        void Test3232()
        {
            // >> radpdfviewer-ai-summarization-block_6-cs
            string key = "your-openai-key";
            SecureString secureKey = new SecureString();
            foreach (char c in key)
            {
                secureKey.AppendChar(c);
            }

            string model = "model-name"; //ex: "gpt-4o-mini"

            var openAIprovider = new Telerik.Windows.Controls.FixedDocumentViewersUI.AIProviders.OpenAISummaryProvider(secureKey, model);
            this.navigationPane.ViewModel.SummaryProvider = openAIprovider;
            // << radpdfviewer-ai-summarization-block_6-cs
        }


        void Test()
        {
            // >> radpdfviewer-ai-summarization-block_9-cs
            ISummaryProvider summaryProvider = this.navigationPane.ViewModel.SummaryProvider;
            summaryProvider.PromptAddition = "Be concise and translate the summary to Bulgarian.";
            // << radpdfviewer-ai-summarization-block_9-cs
        }


        // >> radpdfviewer-ai-summarization-block_10-cs
        private void SummarizationProvider_SummaryResourcesCalculated(object sender, SummaryResourcesCalculatedEventArgs e)
        {
            // set e.ShouldContinueExecution = false; to cancel the summarization process
        }

        // << radpdfviewer-ai-summarization-block_10-cs
        void Test1()
        {
            // >> radpdfviewer-ai-summarization-block_11-cs
            var azureOpenAIprovider = new Telerik.Windows.Controls.FixedDocumentViewersUI.AIProviders.AzureOpenAISummaryProvider(secureKey, endpoint, model);
            azureOpenAIprovider.MaxTokenCount = 1000;
            // << radpdfviewer-ai-summarization-block_11-cs
        }


        // >> radpdfviewer-ai-summarization-block_12-cs
        public class CustomSummaryProvider : ISummaryProvider
        {
            private string promptAddition = string.Empty;
            public string PromptAddition { get => promptAddition; set => promptAddition = value; }

            public string AskQuestion(string question, SimpleTextDocument simpleDocument)
            {
                string documentText = simpleDocument.Text;
                // implement custom logic here
                return "An answer based on the question and the documentText";
            }

            public string GetSummary(SimpleTextDocument simpleDocument)
            {
                string documentText = simpleDocument.Text;
                // implement custom summarizaiton logic here
                return "An answer based on the documentText";
            }
        }
        // << radpdfviewer-ai-summarization-block_12-cs
        void Test5()
        {
            // >> radpdfviewer-ai-summarization-block_13-cs
            this.navigationPane.ViewModel.SummaryProvider = new CustomSummaryProvider();
            // << radpdfviewer-ai-summarization-block_13-cs
        }

        public class SummaryResourcesCalculatedEventArgs : EventArgs
        {

        }
    }    
}