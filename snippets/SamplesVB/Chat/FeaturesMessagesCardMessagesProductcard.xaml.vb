Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesCardMessagesProductcard
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddProductCard()
            ' >> radchat-features-messages-card-messages-productcard-example_1_defining_a_productcard-vb
            Dim productCardMessage As ProductCardMessage = New ProductCardMessage(currentAuthor)

            productCardMessage.Title = "Health Insurance"
            productCardMessage.SubTitle = "Ensure your health now!"
            productCardMessage.Text = "We offer flexible health insurance packages!"
            productCardMessage.CardOrientation = CardOrientation.Portrait
            productCardMessage.CloseAfterReport = True
            productCardMessage.ImageDisplayMode = ImageDisplayMode.Stretch
            productCardMessage.ImageSource = New BitmapImage(New Uri("/Images/insurance-Geico.png", UriKind.RelativeOrAbsolute))
            productCardMessage.RatingItemsCount = 5
            productCardMessage.Price = "Starting from 200$/month"
            productCardMessage.Rating = 3

            chat.AddMessage(productCardMessage)
            ' << radchat-features-messages-card-messages-productcard-example_1_defining_a_productcard-vb
        End Sub
    End Class
End Namespace
