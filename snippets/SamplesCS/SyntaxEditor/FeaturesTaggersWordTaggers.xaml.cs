using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SyntaxEditor.UI;
using Telerik.Windows.SyntaxEditor.Core.Tagging;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesTaggersWordTaggers : Window
    {
        RadSyntaxEditor syntaxEditor = new RadSyntaxEditor();
        public FeaturesTaggersWordTaggers()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-taggers-word-taggers-block_1-cs
            this.syntaxEditor.TextFormatDefinitions.AddLast(ClassificationTypes.Keyword, new TextFormatDefinition(new SolidColorBrush(Colors.Red), FontWeights.Bold, FontStyle = FontStyles.Italic));
            // << radsyntaxeditor-features-taggers-word-taggers-block_1-cs
        }



    }
}