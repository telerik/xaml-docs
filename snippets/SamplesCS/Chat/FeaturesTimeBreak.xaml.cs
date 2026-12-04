using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesTimeBreak : Window
    {
        public FeaturesTimeBreak()
        {
            this.InitializeComponent();
        }

        private Author otherAuthor = new Author("Other Author");
        private RadChat chat = new RadChat();

        private void AddTimeBreak()
        {
            // >> radchat-features-time-break-example_2_adding_timebreak-cs
            var firstTextMessage = new TextMessage(this.otherAuthor, "Hello Peter! How are you?");
            var secondTextMessage = new TextMessage(this.otherAuthor, "I hope I find you well!");
            var thirdTextMessage = new TextMessage(this.otherAuthor, "How is family? ");

            this.chat.AddMessage(firstTextMessage);
            this.chat.AddMessage(secondTextMessage);
            this.chat.AddMessage(thirdTextMessage);

            this.chat.AddTimeBreak(DateTime.Now.DayOfWeek.ToString() + " " + DateTime.Now.TimeOfDay.Hours.ToString() + " : " + DateTime.Now.TimeOfDay.Minutes.ToString());
            // << radchat-features-time-break-example_2_adding_timebreak-cs
        }
    }
}