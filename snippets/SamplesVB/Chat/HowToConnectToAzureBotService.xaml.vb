Imports Newtonsoft.Json
Imports System.Collections.Generic
Imports System.Diagnostics
Imports System.Net.Mail
Imports System.Net.WebSockets
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class HowToConnectToAzureBotService
        Inherits Window
        Private radChat As RadChat = New RadChat()
        Private BotAuthor As Author
        Private ClientAuthor As Author
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchat-how-to-connect-to-azure-bot-service-example_1_setting_up_the_radchat-vb
            BotAuthor = New Author("Virtual Assistant")
            ClientAuthor = New Author("Client")
            radChat.CurrentAuthor = ClientAuthor
            radChat.TypingIndicatorText = "Virtual Assistance is typing..."
            ' << radchat-how-to-connect-to-azure-bot-service-example_1_setting_up_the_radchat-vb

            ' >> radchat-how-to-connect-to-azure-bot-service-example_2_setting_up_the_radchat-vb
            Dim tokenResponse As Conversation = New DirectLineClient("your direct line secret").Tokens.GenerateTokenForNewConversation()

            Me.directLineClient = New DirectLineClient(tokenResponse.Token)
            Me.conversation = directLineClient.Conversations.StartConversation()

            Me.webSocketClient = New WebSocket(conversation.StreamUrl)
            Me.webSocketClient.OnMessage += WebSocketClient_OnMessage
            Me.webSocketClient.Connect()
            ' << radchat-how-to-connect-to-azure-bot-service-example_2_setting_up_the_radchat-vb
        End Sub



        ' >> radchat-how-to-connect-to-azure-bot-service-example_3_adding_a_carouselmessage_to_the_radchat-vb
        Private Sub HandleCarouselMessage(activity As Activity)
            Dim cards As List(Of ImageCardMessage) = New List(Of ImageCardMessage)()
            Dim carouselMessage = New CarouselMessage(MessageDisplayPosition.Inline, BotAuthor, Nothing) With {
    .CloseAfterReport = True
}

            For Each attachment As Attachment In activity.Attachments
                Dim card As HeroCard = JsonConvert.DeserializeObject(Of HeroCard)(attachment.Content.ToString())

                Dim imageCardMessage = New ImageCardMessage(BotAuthor) With {
                    .Title = card.Title,
                    .SubTitle = card.Subtitle,
                    .Text = card.Text
                }
                If card.Images IsNot Nothing AndAlso card.Images.Count > 0 Then
                    imageCardMessage.ImageSource = Me.DownloadImage(card.Images(0).Url)
                End If

                For Each action In card.Buttons
                    imageCardMessage.ReportActions.Add(New ValueResponseAction(imageCardMessage) With {
    .CommandButtonVisibility = Visibility.Visible,
    .DataObjectValue = action.Value,
    .TextResultValue = action.Title,
    .Text = action.Title
})
                Next

                cards.Add(imageCardMessage)
            Next

            carouselMessage.Source = cards
            radChat.AddMessage(carouselMessage)
        End Sub
        ' << radchat-how-to-connect-to-azure-bot-service-example_3_adding_a_carouselmessage_to_the_radchat-vb

        ' >> radchat-how-to-connect-to-azure-bot-service-example_4_adding_suggested_action_to_the_radchat-vb
        Private Sub HandleSuggestedActions(activity As Activity)
            If activity.SuggestedActions IsNot Nothing Then
                radChat.SuggestedActions.Clear()

                If activity.SuggestedActions IsNot Nothing Then
                    For Each action In activity.SuggestedActions.Actions
                        radChat.SuggestedActions.Add(New SuggestedAction(action.Value.ToString()))
                    Next
                End If
            End If
        End Sub
        ' << radchat-how-to-connect-to-azure-bot-service-example_4_adding_suggested_action_to_the_radchat-vb
    End Class
End Namespace
