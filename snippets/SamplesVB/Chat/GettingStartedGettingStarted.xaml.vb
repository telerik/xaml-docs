Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class GettingStartedGettingStarted
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub


        ' >> radchat-getting-started-getting-started-example_3_adding_authors_to_radchat-vb
        Public Partial Class MainWindow
            Inherits Window
            Private currentAuthor As Author
            Private otherAuthor As Author

            Public Sub New()
                InitializeComponent()

                currentAuthor = New Author("Peter")
                otherAuthor = New Author("Steven")
                chat.CurrentAuthor = currentAuthor
            End Sub
        End Class
        ' << radchat-getting-started-getting-started-example_3_adding_authors_to_radchat-vb

        Public Partial Class MainWindow
            Private chat As RadChat = New RadChat()

            Private Sub InitializeComponent()
            End Sub

            ' >> radchat-getting-started-getting-started-example_5_sendmessage_event_handler-vb

            Private Sub RadChat_SendMessage(sender As Object, e As SendMessageEventArgs)
                ' We will handle the event in order to add a new message manually
                e.Handled = True

                Dim updatedMessageText = "[Updated from event handler] " & TryCast(e.Message, TextMessage).Text
                chat.AddMessage(chat.CurrentAuthor, updatedMessageText)
            End Sub
            ' << radchat-getting-started-getting-started-example_5_sendmessage_event_handler-vb
        End Class

        Private Sub RadChat_SendMessage(sender As Object, e As SendMessageEventArgs)

        End Sub
    End Class
End Namespace
