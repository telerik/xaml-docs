Imports Telerik.Windows.Controls
Imports System.Windows
Imports System
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesCalendarmessage
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private currentAuthor As Author = New Author("Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddCalendarMessage()
            ' >> radchat-features-messages-calendarmessage-example_1_defining_a_calendarmessage-vb
            Dim time As Date = New DateTime(2018, 6, 1)
            Dim calendarMessage As CalendarMessage = New CalendarMessage(MessageDisplayPosition.Popup, currentAuthor)

            chat.AddMessage(calendarMessage)
            ' << radchat-features-messages-calendarmessage-example_1_defining_a_calendarmessage-vb
        End Sub
    End Class
End Namespace
