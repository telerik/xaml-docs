Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesCardMessagesImagecard
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddImageCard()
            ' >> radchat-features-messages-card-messages-imagecard-example_1_defining_an_imagecard-vb
            Dim imageCardMessage As ImageCardMessage = New ImageCardMessage(currentAuthor)
            imageCardMessage.ImageSource = New BitmapImage(New Uri("/Images/PeterJohnson.jpg", UriKind.RelativeOrAbsolute))
            imageCardMessage.Title = "Peter Johnson"
            imageCardMessage.SubTitle = "Senior Front-end Developer"
            imageCardMessage.Text = "Peter has an experience of 5 years as a front-end developer."

            chat.AddMessage(imageCardMessage)
            ' << radchat-features-messages-card-messages-imagecard-example_1_defining_an_imagecard-vb
        End Sub
    End Class
End Namespace
