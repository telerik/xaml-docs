Imports Telerik.Windows.Controls
Imports System.Windows
Imports Telerik.Windows.Controls.ConversationalUI

Namespace WpfApplication.SamplesCS.Chat
    Public Partial Class FeaturesMessagesMessageReports
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private otherAuthor As Author = New Author("Other Author")
        Private chat As RadChat = New RadChat()

        Private Sub AddMessageWithReportAction()
            ' >> radchat-features-messages-message-reports-example_1_adding_a_cancelresponseaction-vb
            Dim calendarMessage As CalendarMessage = New CalendarMessage(MessageDisplayPosition.Inline, otherAuthor, Date.Now, Date.Now)
            calendarMessage.ReportActions.Add(New CancelResponseAction(calendarMessage, "Cancel"))
            chat.AddMessage(calendarMessage)
            ' << radchat-features-messages-message-reports-example_1_adding_a_cancelresponseaction-vb
        End Sub

        ' >> radchat-features-messages-message-reports-example_2_handling_the_reportmessageresult_event-vb
        Private Sub chat_ReportMessageResult(sender As Object, e As MessageResultEventArgs)
            If TypeOf e.Message Is CalendarMessage Then
                If e.ReportType = MessageReportType.Commit Then
                    e.PostResultInline = True
                    e.CloseAfterReport = True
                    chat.AddMessage(otherAuthor, "Accepted!")
                ElseIf e.ReportType = MessageReportType.Cancel Then
                    e.CloseAfterReport = True
                    chat.AddMessage(otherAuthor, "Canceled!")
                End If
            End If
        End Sub
        ' << radchat-features-messages-message-reports-example_2_handling_the_reportmessageresult_event-vb
    End Class
End Namespace
