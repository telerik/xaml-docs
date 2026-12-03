using System.Windows;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SyntaxEditor.Tagging.Taggers;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesTaggersOverview : Window
    {
        public RadSyntaxEditor syntaxEditor { get; set; }
        CSharpTagger cSharpTagger;
        public FeaturesTaggersOverview()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-taggers-overview-block_1-cs

            var cSharpTagger = new CSharpTagger(this.syntaxEditor);
            if (!this.syntaxEditor.TaggersRegistry.IsTaggerRegistered(cSharpTagger))
            {
                this.syntaxEditor.TaggersRegistry.RegisterTagger(this.cSharpTagger);
            }

            var textSearchTagger = new TextSearchHighlightTagger(this.syntaxEditor, TextSearchHighlightTagger.SearchFormatDefinition);
            if (!this.syntaxEditor.TaggersRegistry.IsTaggerRegistered(textSearchTagger))
            {
                this.syntaxEditor.TaggersRegistry.RegisterTagger(textSearchTagger);
            }
            // << radsyntaxeditor-features-taggers-overview-block_1-cs
        }



    }
}