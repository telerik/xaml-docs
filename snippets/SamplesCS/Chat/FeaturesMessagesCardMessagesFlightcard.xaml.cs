using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesCardMessagesFlightcard : Window
    {
        public FeaturesMessagesCardMessagesFlightcard()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private Author otherAuthor = new Author("Other Author");
        private RadChat chat = new RadChat();

        private void AddFlightCard()
        {
            // >> radchat-features-messages-card-messages-flightcard-example_1_defining_a_flightcard-cs

            FlightCardMessage flightCardMessage = new FlightCardMessage(this.currentAuthor);

            flightCardMessage.ImageSource = new BitmapImage(new Uri("/Images/plane.png", UriKind.RelativeOrAbsolute));

            FlightInfo departureFlight = new FlightInfo();

            departureFlight.DepartureAirport = "SOF";
            departureFlight.DepartureCity = "Sofia, Bulgaria";
            departureFlight.DepartureDateTime = new DateTime(2018, 5, 1, 7, 40, 0);

            departureFlight.ArrivalAirport = "REK";
            departureFlight.ArrivalCity = "Reykjavik, Iceland";
            departureFlight.ArrivalDateTime = new DateTime(2018, 5, 2, 2, 50, 0);

            flightCardMessage.Flights.Add(departureFlight);

            FlightInfo arrivalFlight = new FlightInfo();

            arrivalFlight.DepartureAirport = "REK";
            arrivalFlight.DepartureCity = "Reykjavik, Iceland";
            arrivalFlight.DepartureDateTime = new DateTime(2018, 5, 9, 9, 50, 0);

            arrivalFlight.ArrivalAirport = "SOF";
            arrivalFlight.ArrivalCity = "Sofia, Bulgaria";
            arrivalFlight.ArrivalDateTime = new DateTime(2018, 5, 9, 19, 37, 0);

            flightCardMessage.Flights.Add(arrivalFlight);

            flightCardMessage.PassengerName = otherAuthor.Name;

            flightCardMessage.Total = "$250.23";

            this.chat.AddMessage(flightCardMessage);
            // << radchat-features-messages-card-messages-flightcard-example_1_defining_a_flightcard-cs
        }
    }
}