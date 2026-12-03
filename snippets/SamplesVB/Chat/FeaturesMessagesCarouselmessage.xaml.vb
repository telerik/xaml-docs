Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Collections.Generic
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesCarouselmessage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddCarouselMessage()
            ' >> radchat-features-messages-carouselmessage-example_1_defining_a_carouselmessage-vb
            Dim imageCards As List(Of ImageCardMessage) = New List(Of ImageCardMessage)()

            Dim imageCardMessagePlane As ImageCardMessage = New ImageCardMessage(currentAuthor)
            imageCardMessagePlane.ImageSource = New BitmapImage(New Uri("/Images/Filhas.png", UriKind.RelativeOrAbsolute))
            imageCardMessagePlane.Title = "Filhas"
            imageCardMessagePlane.CardOrientation = CardOrientation.Portrait
            imageCardMessagePlane.ImageDisplayMode = ImageDisplayMode.Stretch

            imageCards.Add(imageCardMessagePlane)

            Dim imageCardMessageShip As ImageCardMessage = New ImageCardMessage(currentAuthor)
            imageCardMessageShip.ImageSource = New BitmapImage(New Uri("/Images/Casadapaz.png", UriKind.RelativeOrAbsolute))
            imageCardMessageShip.Title = "Casadapaz"
            imageCardMessageShip.CardOrientation = CardOrientation.Portrait
            imageCardMessageShip.ImageDisplayMode = ImageDisplayMode.Stretch

            imageCards.Add(imageCardMessageShip)

            Dim imageCardMessageTrain As ImageCardMessage = New ImageCardMessage(currentAuthor)
            imageCardMessageTrain.ImageSource = New BitmapImage(New Uri("/Images/Hotelresidential.png", UriKind.RelativeOrAbsolute))
            imageCardMessageTrain.Title = "Hotelresidential"
            imageCardMessageTrain.CardOrientation = CardOrientation.Portrait
            imageCardMessageTrain.ImageDisplayMode = ImageDisplayMode.Stretch

            imageCards.Add(imageCardMessageTrain)

            Dim carouselMessage As CarouselMessage = New CarouselMessage(MessageDisplayPosition.Overlay, currentAuthor, imageCards)

            chat.AddMessage(carouselMessage)
            ' << radchat-features-messages-carouselmessage-example_1_defining_a_carouselmessage-vb
        End Sub
    End Class
End Namespace
