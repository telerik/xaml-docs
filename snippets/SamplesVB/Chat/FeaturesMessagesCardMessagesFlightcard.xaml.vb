Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports System.Windows.Media.Imaging
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesCardMessagesFlightcard
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private otherAuthor As Author = New Author("Other Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddFlightCard()
            ' >> radchat-features-messages-card-messages-flightcard-example_1_defining_a_flightcard-vb

            Dim flightCardMessage As FlightCardMessage = New FlightCardMessage(currentAuthor)

            flightCardMessage.ImageSource = New BitmapImage(New Uri("/Images/plane.png", UriKind.RelativeOrAbsolute))

            Dim departureFlight As FlightInfo = New FlightInfo()

            departureFlight.DepartureAirport = "SOF"
            departureFlight.DepartureCity = "Sofia, Bulgaria"
            departureFlight.DepartureDateTime = New DateTime(2018, 5, 1, 7, 40, 0)

            departureFlight.ArrivalAirport = "REK"
            departureFlight.ArrivalCity = "Reykjavik, Iceland"
            departureFlight.ArrivalDateTime = New DateTime(2018, 5, 2, 2, 50, 0)

            flightCardMessage.Flights.Add(departureFlight)

            Dim arrivalFlight As FlightInfo = New FlightInfo()

            arrivalFlight.DepartureAirport = "REK"
            arrivalFlight.DepartureCity = "Reykjavik, Iceland"
            arrivalFlight.DepartureDateTime = New DateTime(2018, 5, 9, 9, 50, 0)

            arrivalFlight.ArrivalAirport = "SOF"
            arrivalFlight.ArrivalCity = "Sofia, Bulgaria"
            arrivalFlight.ArrivalDateTime = New DateTime(2018, 5, 9, 19, 37, 0)

            flightCardMessage.Flights.Add(arrivalFlight)

            flightCardMessage.PassengerName = otherAuthor.Name

            flightCardMessage.Total = "$250.23"

            chat.AddMessage(flightCardMessage)
            ' << radchat-features-messages-card-messages-flightcard-example_1_defining_a_flightcard-vb
        End Sub
    End Class
End Namespace
