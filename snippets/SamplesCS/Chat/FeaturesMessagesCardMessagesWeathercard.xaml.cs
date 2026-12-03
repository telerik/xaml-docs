using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Windows.Media.Imaging;
using Telerik.Windows.Controls.ConversationalUI;
using System.Windows.Controls;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesCardMessagesWeathercard : Window
    {
        public FeaturesMessagesCardMessagesWeathercard()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddWeatherCard()
        {
            // >> radchat-features-messages-card-messages-weathercard-example_1_defining_a_weathercard-cs
            WeatherCardMessage weatherCardMessage = new WeatherCardMessage(this.currentAuthor);
            weatherCardMessage.ActionResultsOrientation = Orientation.Vertical;
            weatherCardMessage.CardOrientation = CardOrientation.Portrait;
            weatherCardMessage.Dew = "6° C";
            weatherCardMessage.Humidity = "81 %";
            weatherCardMessage.ImageSource = new BitmapImage(new Uri("/Images/London.png", UriKind.RelativeOrAbsolute));
            weatherCardMessage.Pressure = "1008.00 mb";
            weatherCardMessage.Temperature = "9 °C";
            weatherCardMessage.Wind = "Wind: 0 mph from W";

            weatherCardMessage.SubTitle = "Partly cloudy";

            weatherCardMessage.Text = "Local Time: " + DateTime.Now.ToString("hh:mm tt");
            weatherCardMessage.Title = "London, UK";

            this.chat.AddMessage(weatherCardMessage);
            // << radchat-features-messages-card-messages-weathercard-example_1_defining_a_weathercard-cs
        }
    }
}