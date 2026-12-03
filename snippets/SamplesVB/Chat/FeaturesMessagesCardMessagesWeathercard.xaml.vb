Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.ConversationalUI
Imports System.Windows.Controls

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesCardMessagesWeathercard
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddWeatherCard()
            ' >> radchat-features-messages-card-messages-weathercard-example_1_defining_a_weathercard-vb
            Dim weatherCardMessage As WeatherCardMessage = New WeatherCardMessage(currentAuthor)
            weatherCardMessage.ActionResultsOrientation = Orientation.Vertical
            weatherCardMessage.CardOrientation = CardOrientation.Portrait
            weatherCardMessage.Dew = "6° C"
            weatherCardMessage.Humidity = "81 %"
            weatherCardMessage.ImageSource = New BitmapImage(New Uri("/Images/London.png", UriKind.RelativeOrAbsolute))
            weatherCardMessage.Pressure = "1008.00 mb"
            weatherCardMessage.Temperature = "9 °C"
            weatherCardMessage.Wind = "Wind: 0 mph from W"

            weatherCardMessage.SubTitle = "Partly cloudy"

            weatherCardMessage.Text = "Local Time: " & Date.Now.ToString("hh:mm tt")
            weatherCardMessage.Title = "London, UK"

            chat.AddMessage(weatherCardMessage)
            ' << radchat-features-messages-card-messages-weathercard-example_1_defining_a_weathercard-vb
        End Sub
    End Class
End Namespace
