using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesCalendarmessage : Window
    {
        public FeaturesMessagesCalendarmessage()
        {
            this.InitializeComponent();
        }

        private Author currentAuthor = new Author("Author");
        private RadChat chat = new RadChat();

        private void AddCalendarMessage()
        {
            // >> radchat-features-messages-calendarmessage-example_1_defining_a_calendarmessage-cs
            DateTime time = new DateTime(2018, 6, 1);
            CalendarMessage calendarMessage = new CalendarMessage(MessageDisplayPosition.Popup, currentAuthor);

            this.chat.AddMessage(calendarMessage);
            // << radchat-features-messages-calendarmessage-example_1_defining_a_calendarmessage-cs
        }
    }
}