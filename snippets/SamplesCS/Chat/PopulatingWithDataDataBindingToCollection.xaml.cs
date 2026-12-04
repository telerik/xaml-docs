using Telerik.Windows.Controls;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using Telerik.Windows.Controls.ConversationalUI;

namespace WpfApplication.SamplesCS.Chat
{
    public partial class PopulatingWithDataDataBindingToCollection : Window
    {
        public PopulatingWithDataDataBindingToCollection()
        {
            this.InitializeComponent();
        }
    }
}

namespace Chat_PopulatingWithDataDataBindingToCollection
{
    // >> radchat-populating-with-data-data-binding-to-collection-example_1_defining_the_messages_view_model-cs
    public class TextMessageModel
    {
        public string Text { get; set; }
        public Author Author { get; set; }
        public DateTime CreationDate { get; set; }
    }
    // << radchat-populating-with-data-data-binding-to-collection-example_1_defining_the_messages_view_model-cs

    // >> radchat-populating-with-data-data-binding-to-collection-example_2_defining_the_main_view_model_and_populating_the_data_source_with_data-cs
    public class MainViewModel
    {
        public ObservableCollection<TextMessageModel> Messages { get; set; }
        public Author CurrentAuthor { get; private set; }

        public MainViewModel()
        {
            this.CurrentAuthor = new Author("Martin");
            this.Messages = new ObservableCollection<TextMessageModel>();

            var otherAuthor = new Author("Virtual Assistant");
            this.Messages.Add(new TextMessageModel() { Text = "Hello Martin,", Author = otherAuthor, CreationDate = DateTime.Now });
            this.Messages.Add(new TextMessageModel() { Text = "I am your Virtual Assistant", Author = otherAuthor, CreationDate = DateTime.Now });
            this.Messages.Add(new TextMessageModel() { Text = "How can I help you?", Author = otherAuthor, CreationDate = DateTime.Now });

            this.Messages.Add(new TextMessageModel() { Text = "Hi", Author = this.CurrentAuthor, CreationDate = DateTime.Now.AddMinutes(5) });
            this.Messages.Add(new TextMessageModel() { Text = "Show me the weather for this week", Author = this.CurrentAuthor, CreationDate = DateTime.Now.AddMinutes(5) });
        }
    }
    // << radchat-populating-with-data-data-binding-to-collection-example_2_defining_the_main_view_model_and_populating_the_data_source_with_data-cs

    // >> radchat-populating-with-data-data-binding-to-collection-example_3_implementing_message_converter-cs
    public class MessageConverter : IMessageConverter
    {
        public MessageBase ConvertItem(object item)
        {
            var messageModel = (TextMessageModel)item;
            return new TextMessage(messageModel.Author, messageModel.Text, messageModel.CreationDate);
        }

        public object ConvertMessage(MessageBase message)
        {
            var textMessage = (TextMessage)message;
            return new TextMessageModel()
            {
                Author = textMessage.Author,
                Text = textMessage.Text,
                CreationDate = textMessage.CreationDate
            };
        }
    }
    // << radchat-populating-with-data-data-binding-to-collection-example_3_implementing_message_converter-cs
}