Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesTextmessage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddTextMessage()
            ' >> radchat-features-messages-textmessage-example_1_defining_a_textmessage-vb
            Dim textMessage = New TextMessage(currentAuthor, "Some text message", "sent", Date.Now)
            textMessage.InlineViewModel.StatusVisibility = Visibility.Visible

            chat.AddMessage(textMessage)
            ' << radchat-features-messages-textmessage-example_1_defining_a_textmessage-vb
        End Sub
    End Class
End Namespace
