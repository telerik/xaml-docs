Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesGifmessage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddGifMessage()
            ' >> radchat-features-messages-gifmessage-example_1_defining_a_gifmessage-vb
            Dim gifMessage As GifMessage = New GifMessage(currentAuthor, New Uri("/Images/pbox.gif", UriKind.Relative))

            chat.AddMessage(gifMessage)
            ' << radchat-features-messages-gifmessage-example_1_defining_a_gifmessage-vb
        End Sub
    End Class
End Namespace
