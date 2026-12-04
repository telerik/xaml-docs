using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SyntaxEditor.Palettes;
using Telerik.Windows.Documents.Model.Themes;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesPalettes : Window
    {
        public FeaturesPalettes()
        {
            this.InitializeComponent();
            string theme = "asd";
            // >> radsyntaxeditor-features-palettes-block_1-cs

            switch (theme)
            {
                case "Crystal_Dark":
                    this.syntaxEditor.Palette = SyntaxPalettes.Dark;
                    break;
                case "Fluent_Dark":
                    this.syntaxEditor.Palette = SyntaxPalettes.Dark;
                    break;
                case "Green_Light":
                    this.syntaxEditor.Palette = SyntaxPalettes.Neutral;
                    break;
                case "Green_Dark":
                    this.syntaxEditor.Palette = SyntaxPalettes.NeutralDark;
                    break;
                case "VisualStudio2013_Dark":
                    this.syntaxEditor.Palette = SyntaxPalettes.Dark;
                    break;
                case "Expression_Dark":
                    this.syntaxEditor.Palette = SyntaxPalettes.NeutralDark;
                    break;
                case "Transparent":
                    this.syntaxEditor.Palette = SyntaxPalettes.Neutral;
                    break;
                default:
                    this.syntaxEditor.Palette = SyntaxPalettes.Light;
                    break;
            }
            // << radsyntaxeditor-features-palettes-block_1-cs

            // >> radsyntaxeditor-features-palettes-block_3-cs

            var customPalette = new SyntaxEditorPalette();
            customPalette.KeywordColor = (Color)ColorConverter.ConvertFromString("#3232eb");
            customPalette.PreprocessorKeywordColor = (Color)ColorConverter.ConvertFromString("#848484");
            customPalette.CommentColor = (Color)ColorConverter.ConvertFromString("#006633");
            customPalette.IdentifierColor = (Color)ColorConverter.ConvertFromString("#000000");
            customPalette.OperatorColor = (Color)ColorConverter.ConvertFromString("#323232");
            customPalette.XmlAttributeColor = (Color)ColorConverter.ConvertFromString("#cc2828");
            customPalette.XmlElementColor = (Color)ColorConverter.ConvertFromString("#824910");
            customPalette.XmlCommentColor = (Color)ColorConverter.ConvertFromString("#007b00");
            customPalette.XmlContentColor = (Color)ColorConverter.ConvertFromString("#474747");
            customPalette.XmlStringColor = (Color)ColorConverter.ConvertFromString("#0066cc");
            customPalette.XmlCharacterDataColor = (Color)ColorConverter.ConvertFromString("#0066cc");
            customPalette.XmlTagColor = (Color)ColorConverter.ConvertFromString("#7070ff");
            this.syntaxEditor.Palette = customPalette;
            // << radsyntaxeditor-features-palettes-block_3-cs
        }





    }
}