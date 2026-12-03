Imports System
Imports System.Security
Imports System.Threading.Tasks
Imports System.Windows
Imports Telerik.Documents.TextRepresentation
Imports Telerik.Windows.Controls.FixedDocumentViewersUI
Imports Telerik.Windows.Controls.FixedDocumentViewersUI.AIProviders

Namespace WpfApplication.SamplesCS.PdfViewer
    Public Partial Class AiSummarization
        Inherits Window
        Private pdfViewerNavigationPanel As RadPdfViewerNavigationPane
        Private secureKey As SecureString
        Private endpoint As String
        Private model As String

        Public Sub New()
            Me.InitializeComponent()
            Dim aiSummaryProvider = Me.navigationPane.ViewModel.SummaryProvider
            ' >> radpdfviewer-ai-summarization-block_4-vb
            ' set the aiSummaryProvider beforehand
            pdfViewerNavigationPanel.ViewModel.SummaryProvider = aiSummaryProvider
            ' << radpdfviewer-ai-summarization-block_4-vb

            ' >> radpdfviewer-ai-summarization-block_5-vb
            Dim key = "your-azure-openai-key"
            Dim secureKey As SecureString = New SecureString()
            For Each c In key
                secureKey.AppendChar(c)
            Next

            Dim endpoint = "https://your-resource-name.openai.azure.com/"
            Dim model = "model-name" 'ex: "gpt-4o-mini"

            Dim azureOpenAIprovider = New AzureOpenAISummaryProvider(secureKey, endpoint, model)
            Me.navigationPane.ViewModel.SummaryProvider = azureOpenAIprovider
            ' << radpdfviewer-ai-summarization-block_5-vb





            ' >> radpdfviewer-ai-summarization-block_8-vb
            Dim textDoc = Me.pdfViewer.Document.ToSimpleTextDocument(Nothing)
            Dim summaryProvider = Me.navigationPane.ViewModel.SummaryProvider
            Task.Run(Sub()
                         Dim summary As String = summaryProvider.GetSummary(textDoc)

                         ' this is required only if you want to update the WPF UI with the result
                         Application.Current.Dispatcher.Invoke(Sub()
                                                                   ' update the UI if needed
                                                               End Sub)
                     End Sub)
            ' << radpdfviewer-ai-summarization-block_8-vb
        End Sub
        Private Sub Test323()
            ' >> radpdfviewer-ai-summarization-block_7-vb
            Dim endpoint = "localhost server" 'ex: "http://localhost:11434/"
            Dim model = "model-name" 'ex: "llama3"

            Dim ollamaProvider = New LlamaSummaryProvider(endpoint, model)
            Me.navigationPane.ViewModel.SummaryProvider = ollamaProvider
            ' << radpdfviewer-ai-summarization-block_7-vb
        End Sub
        Private Sub Test3232()
            ' >> radpdfviewer-ai-summarization-block_6-vb
            Dim key = "your-openai-key"
            Dim secureKey As SecureString = New SecureString()
            For Each c In key
                secureKey.AppendChar(c)
            Next

            Dim model = "model-name" 'ex: "gpt-4o-mini"

            Dim openAIprovider = New OpenAISummaryProvider(secureKey, model)
            Me.navigationPane.ViewModel.SummaryProvider = openAIprovider
            ' << radpdfviewer-ai-summarization-block_6-vb
        End Sub


        Private Sub Test()
            ' >> radpdfviewer-ai-summarization-block_9-vb
            Dim summaryProvider As ISummaryProvider = Me.navigationPane.ViewModel.SummaryProvider
            summaryProvider.PromptAddition = "Be concise and translate the summary to Bulgarian."
            ' << radpdfviewer-ai-summarization-block_9-vb
        End Sub


        ' >> radpdfviewer-ai-summarization-block_10-vb
        Private Sub SummarizationProvider_SummaryResourcesCalculated(sender As Object, e As SummaryResourcesCalculatedEventArgs)
            ' set e.ShouldContinueExecution = false; to cancel the summarization process
        End Sub

        ' << radpdfviewer-ai-summarization-block_10-vb
        Private Sub Test1()
            ' >> radpdfviewer-ai-summarization-block_11-vb
            Dim azureOpenAIprovider = New AzureOpenAISummaryProvider(secureKey, endpoint, model)
            azureOpenAIprovider.MaxTokenCount = 1000
            ' << radpdfviewer-ai-summarization-block_11-vb
        End Sub


        ' >> radpdfviewer-ai-summarization-block_12-vb
        Public Class CustomSummaryProvider
            Implements ISummaryProvider
            Private promptAdditionField As String = String.Empty
            Public Property PromptAddition As String Implements ISummaryProvider.PromptAddition
                Get
                    Return promptAdditionField
                End Get
                Set(value As String)
                    promptAdditionField = value
                End Set
            End Property

            Public Function AskQuestion(question As String, simpleDocument As SimpleTextDocument) As String Implements ISummaryProvider.AskQuestion
                Dim documentText = simpleDocument.Text
                ' implement custom logic here
                Return "An answer based on the question and the documentText"
            End Function

            Public Function GetSummary(simpleDocument As SimpleTextDocument) As String Implements ISummaryProvider.GetSummary
                Dim documentText = simpleDocument.Text
                ' implement custom summarizaiton logic here
                Return "An answer based on the documentText"
            End Function
        End Class
        ' << radpdfviewer-ai-summarization-block_12-vb
        Private Sub Test5()
            ' >> radpdfviewer-ai-summarization-block_13-vb
            Me.navigationPane.ViewModel.SummaryProvider = New CustomSummaryProvider()
            ' << radpdfviewer-ai-summarization-block_13-vb
        End Sub

        Public Class SummaryResourcesCalculatedEventArgs
            Inherits EventArgs

        End Class
    End Class
End Namespace
