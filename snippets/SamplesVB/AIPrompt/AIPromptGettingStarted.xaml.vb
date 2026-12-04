Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.AIPrompt
    Public Partial Class AIPromptGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radaiprompt-aipromptgettingstarted-handlingpromptrequested-vb
        Private Sub OnPromptRequested(sender As Object, e As PromptRequestEventArgs)
            Dim radAIPrompt = CType(sender, RadAIPrompt)

            'You can pass the e.InputText property to your AI model, in order to receive a response.

            Dim responseAIPromptOutputItemModel As AIPromptOutputItemModel = New AIPromptOutputItemModel() With {
    .Title = "Response from your AI model",
    .InputText = e.InputText,
    .ResponseText = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua." ' Here you can set the string value returned from your AI model
}

            radAIPrompt.OutputItems.Add(responseAIPromptOutputItemModel)
        End Sub
        ' << radaiprompt-aipromptgettingstarted-handlingpromptrequested-vb
    End Class
End Namespace
