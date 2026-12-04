using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SyntaxEditor.Taggers;
using Telerik.Windows.SyntaxEditor.Core.Editor;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesTaggersFoldingTaggers : Window
    {
        CSharpFoldingTagger foldingTagger;
        RadSyntaxEditor syntaxEditor;
        public FeaturesTaggersFoldingTaggers()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-taggers-folding-taggers-block_1-cs
            this.foldingTagger = new CSharpFoldingTagger(this.syntaxEditor);
            this.syntaxEditor.TaggersRegistry.RegisterTagger(this.foldingTagger);
            // << radsyntaxeditor-features-taggers-folding-taggers-block_1-cs
        }







    }
    class CustomFoldingTagger : CSharpFoldingTagger
    {
        // >> radsyntaxeditor-features-taggers-folding-taggers-block_2-cs
        public CustomFoldingTagger(ITextDocumentEditor editor) : base(editor)
        {
            this.FoldingRegionDefinitions.Add(new FoldingRegionDefinition("FUNCTION", "END"));
            this.FoldingRegionDefinitions.Add(new FoldingRegionDefinition("IF", "END IF"));
        }
        // << radsyntaxeditor-features-taggers-folding-taggers-block_2-cs

        // >> radsyntaxeditor-features-taggers-folding-taggers-block_3-cs
        protected override string BuildStartRegionBlockPattern(Dictionary<string, string> startToEndMap)
        {
            // returns \bFUNCTION\b|\bIF\b
            return string.Join("|", startToEndMap.Keys.Select(x => string.Format("\\b{0}\\b", x)));
        }

        protected override string BuildEndRegionBlockPattern(Dictionary<string, string> startToEndMap)
        {
            // returns \bEND\b|\bEND IF\b
            return string.Join("|", startToEndMap.Values.Select(x => string.Format("\\b{0}\\b", x)));
        }
        // << radsyntaxeditor-features-taggers-folding-taggers-block_3-cs
    }
}