using Telerik.Windows.Controls;
using System.Windows;
using System;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class FeaturesMessagesMessageReports : Window
    {
        public FeaturesMessagesMessageReports()
        {
            this.InitializeComponent();
        }

        private Author otherAuthor = new Author("Other Author");
        private RadChat chat = new RadChat();

        private void AddMessageWithReportAction()
        {
            // >> radchat-features-messages-message-reports-example_1_adding_a_cancelresponseaction-cs
            CalendarMessage calendarMessage = new CalendarMessage(MessageDisplayPosition.Inline, otherAuthor, DateTime.Now, DateTime.Now);
            calendarMessage.ReportActions.Add(new CancelResponseAction(calendarMessage, "Cancel"));
            this.chat.AddMessage(calendarMessage);
            // << radchat-features-messages-message-reports-example_1_adding_a_cancelresponseaction-cs
        }

        // >> radchat-features-messages-message-reports-example_2_handling_the_reportmessageresult_event-cs
        private void chat_ReportMessageResult(object sender, MessageResultEventArgs e)
        {
            if (e.Message is CalendarMessage)
            {
                if (e.ReportType == MessageReportType.Commit)
                {
                    e.PostResultInline = true;
                    e.CloseAfterReport = true;
                    this.chat.AddMessage(this.otherAuthor, "Accepted!");
                }
                else if (e.ReportType == MessageReportType.Cancel)
                {
                    e.CloseAfterReport = true;
                    this.chat.AddMessage(this.otherAuthor, "Canceled!");
                }
            }
        }
        // << radchat-features-messages-message-reports-example_2_handling_the_reportmessageresult_event-cs
    }
}