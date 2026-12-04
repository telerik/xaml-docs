Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesTimeBreak
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private otherAuthor As Author = New Author("Other Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddTimeBreak()
            ' >> radchat-features-time-break-example_2_adding_timebreak-vb
            Dim firstTextMessage = New TextMessage(otherAuthor, "Hello Peter! How are you?")
            Dim secondTextMessage = New TextMessage(otherAuthor, "I hope I find you well!")
            Dim thirdTextMessage = New TextMessage(otherAuthor, "How is family? ")

            chat.AddMessage(firstTextMessage)
            chat.AddMessage(secondTextMessage)
            chat.AddMessage(thirdTextMessage)

            chat.AddTimeBreak(Date.Now.DayOfWeek.ToString() & " " & Date.Now.TimeOfDay.Hours.ToString() & " : " & Date.Now.TimeOfDay.Minutes.ToString())
            ' << radchat-features-time-break-example_2_adding_timebreak-vb
        End Sub
    End Class
End Namespace
