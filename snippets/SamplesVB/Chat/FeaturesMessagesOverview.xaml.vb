Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesOverview
        Inherits Window
        Private chat As RadChat
        Private currentAuthor As Author
        Private otherAuthor As Author

        Public Sub New()
            Me.InitializeComponent()
        End Sub

        ' >> radchat-features-messages-overview-example_1_handling_the_sendmessage_event-vb
        Private Sub Chat_SendMessage_(sender As Object, e As SendMessageEventArgs)
            Dim author = e.Message.Author
            If author Is chat.CurrentAuthor Then
                chat.AddMessage(currentAuthor, TryCast(e.Message, TextMessage).Text)
                chat.AddMessage(otherAuthor, "Hello world!")

                e.Handled = True
            End If
        End Sub
        ' << radchat-features-messages-overview-example_1_handling_the_sendmessage_event-vb
    End Class
End Namespace
