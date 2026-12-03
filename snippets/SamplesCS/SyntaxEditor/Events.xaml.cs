using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Controls.SyntaxEditor;
using System.Linq;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class Events : Window
    {
        public Events()
        {
            this.InitializeComponent();
        }
        RadSyntaxEditor syntaxEditor;
        // >> radsyntaxeditor-events-block_1-cs

        private void CompletionListWindow_TextInserting(object sender, CompletionListTextInsertingEventArgs e)
        {
            string lineText = this.syntaxEditor.Document.CurrentSnapshot.GetLineFromPosition(this.syntaxEditor.CaretPosition.Index).GetText();
            string[] splitted = lineText.Split(new char[] { ' ' });
            string lastWord = splitted.Last();
            if (e.TextToInsert.ToLower().StartsWith(lastWord.ToLower()))
            {
                int wordLength = lastWord.Length;
                int spanEnd = e.SpanToReplace.Start;
                e.SpanToReplace = Telerik.Windows.SyntaxEditor.Core.Text.Span.FromBounds(spanEnd - wordLength, spanEnd);
            }
        }
        // << radsyntaxeditor-events-block_1-cs

    }
}