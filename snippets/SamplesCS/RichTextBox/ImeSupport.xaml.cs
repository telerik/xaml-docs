using System.Windows;
using System.Windows.Input;
using Telerik.Windows.Controls;
using Telerik.Windows.Documents.UI;
using WpfApplication.SamplesCS.RichTextBox;
using static WpfApplication.SamplesCS.RichTextBox.ImeSupport;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class ImeSupport : Window
    {
        public ImeSupport()
        {
            this.InitializeComponent();
        }

        private RadRichTextBox radRichTextBox = new RadRichTextBox();

        public partial class MainWindow
        {
            private RadRichTextBox radRichTextBox = new RadRichTextBox();
        }

        private void SetCaretFactory()
        {
            // >> radrichtextbox-ime-support-block_7-cs
            this.radRichTextBox.CaretFactory = new SogouCaretFactory();
            // << radrichtextbox-ime-support-block_7-cs
        }

        // >> radrichtextbox-ime-support-block_1-cs
        public void SubscribeToLoadedEvent()
        {
            this.radRichTextBox.Loaded += RadRichTextBox_Loaded;
        }

        private void RadRichTextBox_Loaded(object sender, RoutedEventArgs e)
        {
            this.radRichTextBox.UsePreviousVersionOfMicrosoftIme = true;
        }

        // << radrichtextbox-ime-support-block_1-cs

        // >> radrichtextbox-ime-support-block_3-cs
        public class SogouCaret : Caret
        {
            protected override void OnTextInputStart(object sender, TextCompositionEventArgs e)
            {
                base.OnTextInputStart(sender, e);
            }

            protected override void OnTextInputUpdate(object sender, TextCompositionEventArgs e)
            {
                base.OnTextInputUpdate(sender, e);
            }

            protected override void OnTextInput(TextCompositionEventArgs e)
            {
                base.OnTextInput(e);
            }
        }
        // << radrichtextbox-ime-support-block_3-cs

        // >> radrichtextbox-ime-support-block_5-cs
        public class SogouCaretFactory : ICaretFactory
        {
            public Caret CreateCaret()
            {
                return new SogouCaret();
            }
        }
        // << radrichtextbox-ime-support-block_5-cs
    }
}