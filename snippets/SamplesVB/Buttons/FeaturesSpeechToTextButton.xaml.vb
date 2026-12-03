Imports System
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows
Imports System.Windows.Controls
Imports Telerik.SpeechRecognizer
Imports Telerik.Windows.Controls
Imports Telerik.Windows.Documents.Layout

Namespace WpfApplication.SamplesCS.Buttons
    Public Partial Class FeaturesSpeechToTextButton
        Inherits Window
        Private textBoxInput As TextBox

        Public Sub New()

            ' >> radbuttons-features-speech-to-text-button-getting_the_current_status_of_the_recognizer-vb
            Dim state As SpeechRecognizerState = Me.speechToTextButton.State
            ' << radbuttons-features-speech-to-text-button-getting_the_current_status_of_the_recognizer-vb
        End Sub

        ' >> radbuttons-features-speech-to-text-button-using_the_speechrecognized_event-vb
        Private Sub RadSpeechToTextButton_SpeechRecognized(sender As Object, e As SpeechRecognizerSpeechRecognizedEventArgs)
            Dim fullText = e.FullText
        End Sub
        ' << radbuttons-features-speech-to-text-button-using_the_speechrecognized_event-vb

        ' >> radbuttons-features-speech-to-text-button-defining_a_speechrecognized_event_handler-vb
        Private Sub RadSpeechToTextButton_SpeechRecognized2(sender As Object, e As SpeechRecognizerSpeechRecognizedEventArgs)
            Dim fullText = e.FullText
            Dim confidenceScore = e.FullTextConfidenceScore
        End Sub
        ' << radbuttons-features-speech-to-text-button-defining_a_speechrecognized_event_handler-vb



        ' >> radbuttons-features-speech-to-text-button-defining_a_erroroccurred_event_handler-vb
        Private Sub Btn_ErrorOccurred(sender As Object, e As SpeechRecognizerErrorOccurredEventArgs)
            Dim errorMessage = e.Message
            Dim exception = e.Exception
        End Sub
        ' << radbuttons-features-speech-to-text-button-defining_a_erroroccurred_event_handler-vb

        ' >> radbuttons-features-speech-to-text-button-replacing_the_tooltip_content_of_the_button_when_in_ready_and_listening_states-vb
        Private Sub RadSpeechToTextButton_CalloutOpening(sender As Object, e As SpeechToTextTooltipOpeningEventArgs)
            Dim button = CType(sender, RadSpeechToTextButton)
            If button.State = SpeechRecognizerState.Ready Then
                e.Callout.Content = "Click when you're ready to speak"
            ElseIf button.State = SpeechRecognizerState.Listening Then
                e.Callout.Content = "I’m listening"
            End If
        End Sub
        ' << radbuttons-features-speech-to-text-button-replacing_the_tooltip_content_of_the_button_when_in_ready_and_listening_states-vb
        Private speechToTextButton1 As RadSpeechToTextButton
        ' >> radbuttons-features-speech-to-text-button-adding_extra_states_and_adjust_their_content-vb
        Public Sub MainWindow()
            speechToTextButton1.ToolTipStates.Add(SpeechRecognizerState.StartingListening)
            speechToTextButton1.ToolTipStates.Add(SpeechRecognizerState.Faulted)
        End Sub

        Private Sub RadSpeechToTextButton_CalloutOpening0(sender As Object, e As SpeechToTextTooltipOpeningEventArgs)
            Dim button = CType(sender, RadSpeechToTextButton)
            If button.State = SpeechRecognizerState.StartingListening Then
                e.Callout.Content = "Starting listening..."
            ElseIf button.State = SpeechRecognizerState.Faulted Then
                e.Callout.Content = "Error"
            End If
        End Sub
        ' << radbuttons-features-speech-to-text-button-adding_extra_states_and_adjust_their_content-vb

        ' >> radbuttons-features-speech-to-text-button-using_the_calloutopening_event_to_cancel_the_tooltip_opening-vb
        Private Sub RadSpeechToTextButton_CalloutOpening1(sender As Object, e As SpeechToTextTooltipOpeningEventArgs)
            e.Cancel = True
        End Sub
        ' << radbuttons-features-speech-to-text-button-using_the_calloutopening_event_to_cancel_the_tooltip_opening-vb

        ' >> radbuttons-features-speech-to-text-button-using_the_calloutopening_event_to_change_the_show_close_animation-vb
        Private Sub RadSpeechToTextButton_CalloutOpening2(sender As Object, e As SpeechToTextTooltipOpeningEventArgs)
            Dim settings = e.CalloutPopupSettings
            settings.CloseAnimationType = CalloutAnimation.FadeAndScale
            settings.ShowAnimationType = CalloutAnimation.FadeAndScale
        End Sub
        ' << radbuttons-features-speech-to-text-button-using_the_calloutopening_event_to_change_the_show_close_animation-vb



        ' >> radbuttons-features-speech-to-text-button-implementing_custom_speech_recognizer-vb
        Public Class CustomSpeechRecognizer
            Implements IRadSpeechRecognizer
            Private Const MockText As String = "This is a mocked speech recognizer response for testing purposes and it will not really do a voice transcription in your system."

            Private stateField As SpeechRecognizerState
            Private reportingSessionId As Integer

            Public Property State As SpeechRecognizerState Implements IRadSpeechRecognizer.State
                Get
                    Return stateField
                End Get
                Private Set(value As SpeechRecognizerState)
                    If stateField <> value Then
                        stateField = value
                        RaiseEvent StateChanged(Me, EventArgs.Empty)
                    End If
                End Set
            End Property

            Public Event StateChanged As EventHandler Implements IRadSpeechRecognizer.StateChanged
            Public Event ErrorOccurred As EventHandler(Of SpeechRecognizerErrorOccurredEventArgs) Implements IRadSpeechRecognizer.ErrorOccurred
            Public Event SpeechRecognized As EventHandler(Of SpeechRecognizerSpeechRecognizedEventArgs) Implements IRadSpeechRecognizer.SpeechRecognized

            Public Function Init(context As SpeechRecognizerInitializationContext) As Task Implements IRadSpeechRecognizer.Init
                State = SpeechRecognizerState.Ready
                reportingSessionId += 1
                Return Task.CompletedTask
            End Function

            Public Function StartListening() As Task Implements IRadSpeechRecognizer.StartListening
                State = SpeechRecognizerState.StartingListening
                reportingSessionId += 1
                Dim localSessionId = reportingSessionId

                Call Task.Run(Sub()
                                  State = SpeechRecognizerState.Listening
                                  Dim i = 0
                                  Dim words = MockText.Split(" "c, StringSplitOptions.RemoveEmptyEntries)
                                  Dim fullText = String.Empty

                                  While True
                                      Dim word = words(i Mod words.Length)
                                      fullText += $" {word}"
                                      i += 1

                                      Thread.Sleep(333)

                                      If localSessionId <> reportingSessionId Then
                                          Exit While
                                      End If

                                      RaiseEvent SpeechRecognized(Me, New SpeechRecognizerSpeechRecognizedEventArgs(fullText))
                                  End While
                              End Sub)

                Return Task.CompletedTask
            End Function

            Public Async Function StopListening() As Task Implements IRadSpeechRecognizer.StopListening
                State = SpeechRecognizerState.Ready
                reportingSessionId += 1
                Await Task.Yield()
            End Function

            Public Function Reset() As Task Implements IRadSpeechRecognizer.Reset
                State = SpeechRecognizerState.NotInitialized
                reportingSessionId += 1
                Return Task.CompletedTask
            End Function

            Public Function DisposeAsync() As ValueTask
                State = SpeechRecognizerState.Disposed
                reportingSessionId += 1
                Return New ValueTask(Task.CompletedTask)
            End Function

            Public Sub Dispose() Implements IDisposable.Dispose

            End Sub
        End Class
        ' << radbuttons-features-speech-to-text-button-implementing_custom_speech_recognizer-vb
        Public Class ValueTask
            Public Sub New(task As Task)
            End Sub
        End Class
        ' >> radbuttons-features-speech-to-text-button-assigning_the_custom_speech_recognizer_and_handling_the_result-vb
        Public Sub Example()
            speechToTextButton1.SpeechRecognizerCreator = Function() New CustomSpeechRecognizer()
        End Sub

        Private Sub RadSpeechToTextButton_SpeechRecognized1(sender As Object, e As SpeechRecognizerSpeechRecognizedEventArgs)
            Dim fullText = e.FullText
            Me.tbInput.Text = fullText
            Me.tbInput.CaretIndex = Me.tbInput.Text.Length
        End Sub
        ' << radbuttons-features-speech-to-text-button-assigning_the_custom_speech_recognizer_and_handling_the_result-vb
    End Class
    ' >> radbuttons-features-speech-to-text-button-defining_custom_content_template_selector-vb
    Public Class CustomContentTemplateSelector
        Inherits DataTemplateSelector
        Public Property ReadyTemplate As DataTemplate
        Public Property StartingListeningTemplate As DataTemplate
        Public Property ListeningTemplate As DataTemplate

        Public Overrides Function SelectTemplate(item As Object, container As DependencyObject) As DataTemplate
            Dim state = CType(item, SpeechRecognizerState)
            If state = SpeechRecognizerState.Ready Then
                Return ReadyTemplate
            ElseIf state = SpeechRecognizerState.StartingListening Then
                Return StartingListeningTemplate
            ElseIf state = SpeechRecognizerState.Listening Then
                Return ListeningTemplate
            End If
            Return ReadyTemplate
        End Function
    End Class
    ' << radbuttons-features-speech-to-text-button-defining_custom_content_template_selector-vb


End Namespace
