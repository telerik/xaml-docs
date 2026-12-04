Imports Telerik.Windows.Controls
Imports System.Windows
Imports System.Collections.Generic
Imports System.Windows.Controls
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesListmessage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddListMessage()
            ' >> radchat-features-messages-listmessage-example_1_defining_an_listmessage-vb
            Dim coffee As List(Of String) = New List(Of String)()
            coffee.Add("Caffe Latte")
            coffee.Add("Cafe mocha")
            coffee.Add("Frappuccino")
            coffee.Add("Cuban espresso")
            coffee.Add("Iced Coffee")
            coffee.Add("Americano")

            Dim listMessageInline As ListMessage = New ListMessage(MessageDisplayPosition.Inline, currentAuthor, coffee, SelectionMode.Single)

            chat.AddMessage(listMessageInline)
            ' << radchat-features-messages-listmessage-example_1_defining_an_listmessage-vb
        End Sub
    End Class
End Namespace
