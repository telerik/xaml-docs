using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.SyntaxEditor.Core.Tagging;
using Telerik.Windows.SyntaxEditor.Core.Editor;
using System.Collections.Generic;
using Telerik.Windows.SyntaxEditor.Core.Text;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesTaggersCustomTagger : Window
    {
        RadSyntaxEditor syntaxEditor;
        SimpleToolTipTagger simpleToolTipTagger;
        public FeaturesTaggersCustomTagger()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-taggers-custom-tagger-block_2-cs

            var simpleToolTipTagger = new SimpleToolTipTagger(this.syntaxEditor);
            if (!this.syntaxEditor.TaggersRegistry.IsTaggerRegistered(simpleToolTipTagger))
            {
                this.syntaxEditor.TaggersRegistry.RegisterTagger(this.simpleToolTipTagger);
            }
            simpleToolTipTagger.UpdateSearchWord("Telerik");
            // << radsyntaxeditor-features-taggers-custom-tagger-block_2-cs
        }

        // >> radsyntaxeditor-features-taggers-custom-tagger-block_1-cs

        public class SimpleToolTipTagger : TaggerBase<ToolTipTag>
        {
            private string searchWord;

            public SimpleToolTipTagger(ITextDocumentEditor editor)
                : base(editor)
            {
            }

            public override IEnumerable<TagSpan<ToolTipTag>> GetTags(NormalizedSnapshotSpanCollection spans)
            {
                if (string.IsNullOrEmpty(this.searchWord))
                {
                    yield break;
                }

                TextSnapshot snapshot = this.Document.CurrentSnapshot;
                foreach (TextSnapshotSpan snapshotSpan in spans)
                {
                    string lineString = snapshotSpan.GetText();
                    int index = lineString.IndexOf(this.searchWord);
                    while (index != -1)
                    {
                        TextSnapshotSpan tempSnapshotSpan = new TextSnapshotSpan(snapshot,
                            new Span(snapshotSpan.Start + index, searchWord.Length));

                        yield return new TagSpan<ToolTipTag>(tempSnapshotSpan, new ToolTipTag("Sample tooltip " + searchWord));

                        index = lineString.IndexOf(this.searchWord, index + this.searchWord.Length);
                    }
                }
            }

            public void UpdateSearchWord(string newSearchWord)
            {
                this.searchWord = newSearchWord;
                this.CallOnTagsChanged(this.Document.CurrentSnapshot.Span);
            }
        }
        // << radsyntaxeditor-features-taggers-custom-tagger-block_1-cs



    }
}