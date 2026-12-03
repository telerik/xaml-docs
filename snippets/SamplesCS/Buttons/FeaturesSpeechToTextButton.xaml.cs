using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Telerik.SpeechRecognizer;
using Telerik.Windows.Controls;
using Telerik.Windows.Documents.Layout;

namespace WpfApplication.SamplesCS.Buttons
{
    public partial class FeaturesSpeechToTextButton : Window
    {
        TextBox textBoxInput;

        public FeaturesSpeechToTextButton()
        {

            // >> radbuttons-features-speech-to-text-button-getting_the_current_status_of_the_recognizer-cs
            SpeechRecognizerState state = this.speechToTextButton.State;
            // << radbuttons-features-speech-to-text-button-getting_the_current_status_of_the_recognizer-cs
        }

        // >> radbuttons-features-speech-to-text-button-using_the_speechrecognized_event-cs
        private void RadSpeechToTextButton_SpeechRecognized(object sender, Telerik.SpeechRecognizer.SpeechRecognizerSpeechRecognizedEventArgs e)
        {
            string fullText = e.FullText;
        }
        // << radbuttons-features-speech-to-text-button-using_the_speechrecognized_event-cs

        // >> radbuttons-features-speech-to-text-button-defining_a_speechrecognized_event_handler-cs
        private void RadSpeechToTextButton_SpeechRecognized2(object sender, Telerik.SpeechRecognizer.SpeechRecognizerSpeechRecognizedEventArgs e)
        {
            string fullText = e.FullText;
            double confidenceScore = e.FullTextConfidenceScore;
        }
        // << radbuttons-features-speech-to-text-button-defining_a_speechrecognized_event_handler-cs



        // >> radbuttons-features-speech-to-text-button-defining_a_erroroccurred_event_handler-cs
        private void Btn_ErrorOccurred(object sender, Telerik.SpeechRecognizer.SpeechRecognizerErrorOccurredEventArgs e)
        {
            string errorMessage = e.Message;
            Exception exception = e.Exception;
        }
        // << radbuttons-features-speech-to-text-button-defining_a_erroroccurred_event_handler-cs

        // >> radbuttons-features-speech-to-text-button-replacing_the_tooltip_content_of_the_button_when_in_ready_and_listening_states-cs
        private void RadSpeechToTextButton_CalloutOpening(object sender, SpeechToTextTooltipOpeningEventArgs e)
        {
            var button = (RadSpeechToTextButton)sender;
            if (button.State == SpeechRecognizerState.Ready)
            {
                e.Callout.Content = "Click when you're ready to speak";
            }
            else if (button.State == SpeechRecognizerState.Listening)
            {
                e.Callout.Content = "I’m listening";
            }
        }
        // << radbuttons-features-speech-to-text-button-replacing_the_tooltip_content_of_the_button_when_in_ready_and_listening_states-cs
        RadSpeechToTextButton speechToTextButton1;
        // >> radbuttons-features-speech-to-text-button-adding_extra_states_and_adjust_their_content-cs
        public void MainWindow()
        {
            this.speechToTextButton1.ToolTipStates.Add(SpeechRecognizerState.StartingListening);
            this.speechToTextButton1.ToolTipStates.Add(SpeechRecognizerState.Faulted);
        }

        private void RadSpeechToTextButton_CalloutOpening0(object sender, SpeechToTextTooltipOpeningEventArgs e)
        {
            var button = (RadSpeechToTextButton)sender;
            if (button.State == SpeechRecognizerState.StartingListening)
            {
                e.Callout.Content = "Starting listening...";
            }
            else if (button.State == SpeechRecognizerState.Faulted)
            {
                e.Callout.Content = "Error";
            }
        }
        // << radbuttons-features-speech-to-text-button-adding_extra_states_and_adjust_their_content-cs

        // >> radbuttons-features-speech-to-text-button-using_the_calloutopening_event_to_cancel_the_tooltip_opening-cs
        private void RadSpeechToTextButton_CalloutOpening1(object sender, SpeechToTextTooltipOpeningEventArgs e)
        {
            e.Cancel = true;
        }
        // << radbuttons-features-speech-to-text-button-using_the_calloutopening_event_to_cancel_the_tooltip_opening-cs

        // >> radbuttons-features-speech-to-text-button-using_the_calloutopening_event_to_change_the_show_close_animation-cs
        private void RadSpeechToTextButton_CalloutOpening2(object sender, SpeechToTextTooltipOpeningEventArgs e)
        {
            CalloutPopupSettings settings = e.CalloutPopupSettings;
            settings.CloseAnimationType = CalloutAnimation.FadeAndScale;
            settings.ShowAnimationType = CalloutAnimation.FadeAndScale;
        }
        // << radbuttons-features-speech-to-text-button-using_the_calloutopening_event_to_change_the_show_close_animation-cs



        // >> radbuttons-features-speech-to-text-button-implementing_custom_speech_recognizer-cs
        public class CustomSpeechRecognizer : IRadSpeechRecognizer
        {
            private const string MockText = "This is a mocked speech recognizer response for testing purposes and it will not really do a voice transcription in your system.";

            private SpeechRecognizerState state;
            private int reportingSessionId;

            public SpeechRecognizerState State
            {
                get => this.state;
                private set
                {
                    if (this.state != value)
                    {
                        this.state = value;
                        this.StateChanged?.Invoke(this, EventArgs.Empty);
                    }
                }
            }

            public event EventHandler StateChanged;
            public event EventHandler<SpeechRecognizerErrorOccurredEventArgs> ErrorOccurred;
            public event EventHandler<SpeechRecognizerSpeechRecognizedEventArgs> SpeechRecognized;

            public Task Init(SpeechRecognizerInitializationContext context)
            {
                this.State = SpeechRecognizerState.Ready;
                this.reportingSessionId++;
                return Task.CompletedTask;
            }

            public Task StartListening()
            {
                this.State = SpeechRecognizerState.StartingListening;
                this.reportingSessionId++;
                int localSessionId = this.reportingSessionId;

                Task.Run(() =>
                {
                    this.State = SpeechRecognizerState.Listening;
                    int i = 0;
                    string[] words = MockText.Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);
                    string fullText = string.Empty;

                    while (true)
                    {
                        string word = words[i % words.Length];
                        fullText += $" {word}";
                        i++;

                        Thread.Sleep(333);

                        if (localSessionId != this.reportingSessionId)
                        {
                            break;
                        }

                        this.SpeechRecognized?.Invoke(this, new SpeechRecognizerSpeechRecognizedEventArgs(fullText));
                    }
                });

                return Task.CompletedTask;
            }

            public async Task StopListening()
            {
                this.State = SpeechRecognizerState.Ready;
                this.reportingSessionId++;
                await Task.Yield();
            }

            public Task Reset()
            {
                this.State = SpeechRecognizerState.NotInitialized;
                this.reportingSessionId++;
                return Task.CompletedTask;
            }

            public ValueTask DisposeAsync()
            {
                this.State = SpeechRecognizerState.Disposed;
                this.reportingSessionId++;
                return new ValueTask(Task.CompletedTask);
            }

            public void Dispose()
            {

            }
        }
        // << radbuttons-features-speech-to-text-button-implementing_custom_speech_recognizer-cs
        public class ValueTask
        {
            public ValueTask(Task task)
            {
            }
        }
        // >> radbuttons-features-speech-to-text-button-assigning_the_custom_speech_recognizer_and_handling_the_result-cs
        public void Example()
        {
            this.speechToTextButton1.SpeechRecognizerCreator = () =>
            {
                return new CustomSpeechRecognizer();
            };
        }

        private void RadSpeechToTextButton_SpeechRecognized1(object sender, Telerik.SpeechRecognizer.SpeechRecognizerSpeechRecognizedEventArgs e)
        {
            string fullText = e.FullText;
            this.tbInput.Text = fullText;
            this.tbInput.CaretIndex = this.tbInput.Text.Length;
        }
        // << radbuttons-features-speech-to-text-button-assigning_the_custom_speech_recognizer_and_handling_the_result-cs
    }
    // >> radbuttons-features-speech-to-text-button-defining_custom_content_template_selector-cs
    public class CustomContentTemplateSelector : DataTemplateSelector
    {
        public DataTemplate ReadyTemplate { get; set; }
        public DataTemplate StartingListeningTemplate { get; set; }
        public DataTemplate ListeningTemplate { get; set; }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            var state = (SpeechRecognizerState)item;
            if (state == SpeechRecognizerState.Ready)
            {
                return ReadyTemplate;
            }
            else if (state == SpeechRecognizerState.StartingListening)
            {
                return StartingListeningTemplate;
            }
            else if (state == SpeechRecognizerState.Listening)
            {
                return ListeningTemplate;
            }
            return ReadyTemplate;
        }
    }
    // << radbuttons-features-speech-to-text-button-defining_custom_content_template_selector-cs


}