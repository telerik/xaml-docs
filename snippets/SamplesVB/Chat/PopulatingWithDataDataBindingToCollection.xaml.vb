Imports System.Windows
Imports System.Collections.ObjectModel
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class PopulatingWithDataDataBindingToCollection
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub
    End Class
End Namespace

Namespace Chat_PopulatingWithDataDataBindingToCollection
    ' >> radchat-populating-with-data-data-binding-to-collection-example_1_defining_the_messages_view_model-vb
    Public Class TextMessageModel
        Public Property Text As String
        Public Property Author As Author
        Public Property CreationDate As Date
    End Class
    ' << radchat-populating-with-data-data-binding-to-collection-example_1_defining_the_messages_view_model-vb

    ' >> radchat-populating-with-data-data-binding-to-collection-example_2_defining_the_main_view_model_and_populating_the_data_source_with_data-vb
    Public Class MainViewModel
        Private _CurrentAuthor As Telerik.Windows.Controls.ConversationalUI.Author
        Public Property Messages As ObservableCollection(Of TextMessageModel)

        Public Property CurrentAuthor As Author
            Get
                Return _CurrentAuthor
            End Get
            Private Set(value As Author)
                _CurrentAuthor = value
            End Set
        End Property

        Public Sub New()
            CurrentAuthor = New Author("Martin")
            Messages = New ObservableCollection(Of TextMessageModel)()

            Dim otherAuthor = New Author("Virtual Assistant")
            Messages.Add(New TextMessageModel() With {
                .Text = "Hello Martin,",
                .Author = otherAuthor,
                .CreationDate = Date.Now
            })
            Messages.Add(New TextMessageModel() With {
                .Text = "I am your Virtual Assistant",
                .Author = otherAuthor,
                .CreationDate = Date.Now
            })
            Messages.Add(New TextMessageModel() With {
                .Text = "How can I help you?",
                .Author = otherAuthor,
                .CreationDate = Date.Now
            })

            Messages.Add(New TextMessageModel() With {
                .Text = "Hi",
                .Author = CurrentAuthor,
                .CreationDate = Date.Now.AddMinutes(5)
            })
            Messages.Add(New TextMessageModel() With {
                .Text = "Show me the weather for this week",
                .Author = CurrentAuthor,
                .CreationDate = Date.Now.AddMinutes(5)
            })
        End Sub
    End Class
    ' << radchat-populating-with-data-data-binding-to-collection-example_2_defining_the_main_view_model_and_populating_the_data_source_with_data-vb

    ' >> radchat-populating-with-data-data-binding-to-collection-example_3_implementing_message_converter-vb
    Public Class MessageConverter
        Implements IMessageConverter
        Public Function ConvertItem(item As Object) As MessageBase Implements IMessageConverter.ConvertItem
            Dim messageModel = CType(item, TextMessageModel)
            Return New TextMessage(messageModel.Author, messageModel.Text, messageModel.CreationDate)
        End Function

        Public Function ConvertMessage(message As MessageBase) As Object Implements IMessageConverter.ConvertMessage
            Dim textMessage = CType(message, TextMessage)
            Return New TextMessageModel() With {
    .Author = textMessage.Author,
    .Text = textMessage.Text,
    .CreationDate = textMessage.CreationDate
}
        End Function
    End Class
    ' << radchat-populating-with-data-data-binding-to-collection-example_3_implementing_message_converter-vb
End Namespace
