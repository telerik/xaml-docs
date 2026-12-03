Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.ConversationalUI
Imports System.Windows.Media

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesImagemessage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddImageMessage()
            ' >> radchat-features-messages-imagemessage-example_1_defining_an_imagemessage-vb
            Dim imageMessage As ImageMessage = New ImageMessage(currentAuthor, New BitmapImage(New Uri("/Images/dog.jpeg", UriKind.RelativeOrAbsolute)))

            chat.AddMessage(imageMessage)
            ' << radchat-features-messages-imagemessage-example_1_defining_an_imagemessage-vb
        End Sub

        Private Sub SetImageMessageStretchAndSize()
            ' >> radchat-features-messages-imagemessage-example_2_setting_the_stretch_and_size_of_the_message-vb
            Dim imageMessage As ImageMessage = New ImageMessage(currentAuthor, New BitmapImage(New Uri("/Images/dog.jpeg", UriKind.RelativeOrAbsolute)))

            imageMessage.Stretch = Stretch.Fill
            imageMessage.Size = New Size(150, 90)

            chat.AddMessage(imageMessage)
            ' << radchat-features-messages-imagemessage-example_2_setting_the_stretch_and_size_of_the_message-vb
        End Sub
    End Class
End Namespace
