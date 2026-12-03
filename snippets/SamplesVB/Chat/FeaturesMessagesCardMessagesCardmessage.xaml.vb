Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesCardMessagesCardmessage
        Inherits Window
        Private chat As RadChat = New RadChat()
        Private currentAuthor As Author = New Author("Author")
        Public Sub New()
            Me.InitializeComponent()
            ' >> radchat-features-messages-card-messages-cardmessage-example_1_defining_an_cardmessage-vb
            Dim cardMEssage As CardMessage = New CardMessage(currentAuthor)
            cardMEssage.ActionResultsOrientation = Orientation.Vertical
            cardMEssage.Title = "Peter Johnson"
            cardMEssage.SubTitle = "Senior Front-end Developer "
            cardMEssage.Text = "Peter has an experience of 5 years as a front-end developer."

            chat.AddMessage(cardMEssage)
            ' << radchat-features-messages-card-messages-cardmessage-example_1_defining_an_cardmessage-vb
        End Sub


    End Class
End Namespace
