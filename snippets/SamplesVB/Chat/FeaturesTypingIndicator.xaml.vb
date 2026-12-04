Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesTypingIndicator
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private otherAuthor As Author = New Author("Other Author")
        Private chat As RadChat = New RadChat()

        Private Sub SetTypingIndicator()
            ' >> radchat-features-typing-indicator-example_1_setting_the_typingindicator-vb
            Dim textMessage = New TextMessage(currentAuthor, "Hello", "sent")
            textMessage.InlineViewModel.StatusVisibility = Visibility.Visible

            chat.AddMessage(textMessage)

            chat.TypingIndicatorText = otherAuthor.Name & " is typing..."
            chat.TypingIndicatorVisibility = Visibility.Visible
            chat.TypingIndicatorIcon = New BitmapImage(New Uri("/Images/PeterJohnson.jpeg", UriKind.RelativeOrAbsolute))
            ' << radchat-features-typing-indicator-example_1_setting_the_typingindicator-vb
        End Sub
    End Class
End Namespace
