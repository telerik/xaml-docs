Imports System.Windows
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.AIPrompt
    Public Partial Class Events
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radaiprompt-events-using_the_promptrequest_event_to_add_a_new_response_in_the_aiprompt_control-vb
        Private Sub OnPromptRequested(sender As Object, e As PromptRequestEventArgs)
            Dim radAIPrompt = CType(sender, RadAIPrompt)

            'You can pass the e.InputText property to your AI model, in order to receive a response.

            Dim responseAIPromptOutputItemModel As AIPromptOutputItemModel = New AIPromptOutputItemModel() With {
    .Title = "My Title",
    .InputText = e.InputText,
    .ResponseText = "My AI model response" ' Here you can set the string value returned from your AI model
}

            'Adding the response from your AI model to the RadAIPrompt control
            radAIPrompt.OutputItems.Add(responseAIPromptOutputItemModel)
        End Sub
        ' << radaiprompt-events-using_the_promptrequest_event_to_add_a_new_response_in_the_aiprompt_control-vb
    End Class
End Namespace
