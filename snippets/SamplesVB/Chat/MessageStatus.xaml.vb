Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class MessageStatus
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private radChat As RadChat = New RadChat()

        Private Sub CreateMessageAndSetStatus()
            ' >> radchat-message-status-creating_a_new_message_and_setting_the_message_status-vb
            Dim message = New TextMessage(radChat.CurrentAuthor, "Hi there ☺")
            message.InlineViewModel.StatusVisibility = Visibility.Visible
            message.InlineViewModel.Status = "Sent"
            radChat.AddMessage(message)
            ' << radchat-message-status-creating_a_new_message_and_setting_the_message_status-vb
        End Sub

        Private Sub UpdateMessageStatus()
            ' >> radchat-message-status-updating_the_message_status-vb
            Dim message = TryCast(radChat.GetMessageByIndex(0), TextMessage)
            message.InlineViewModel.Status = "Delivered"
            ' << radchat-message-status-updating_the_message_status-vb
        End Sub
    End Class
End Namespace
