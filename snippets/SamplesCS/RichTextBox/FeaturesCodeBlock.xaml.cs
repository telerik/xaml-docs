using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.Code;
using Telerik.Windows.Documents.Model.Styles;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesCodeBlock : Window
    {
        public FeaturesCodeBlock()
        {
            this.InitializeComponent();
        }

        private readonly RadRichTextBox radRichTextBox = new RadRichTextBox();

        private void InsertCodeBlock()
        {
        // >> radrichtextbox-features-code-block-block_1-cs
        string code = "this.IsCodeBlock = true;\nthis.IsCodeBlock = false;\nthis.IsCodeBlock = true;";
        CodeFormattingSettings formattingSettings = new CodeFormattingSettings(CodeLanguages.CSharp);
        formattingSettings.IsLineNumberingEnabled = true;
	formattingSettings.IsAlternatingLinesEnabled = true;

	this.radRichTextBox.InsertCodeBlock(code, formattingSettings);
// << radrichtextbox-features-code-block-block_1-cs
        }

        private void DeleteCodeBlock(CodeAnnotationRangeStart codeBlockRangeStart)
        {
// >> radrichtextbox-features-code-block-block_2-cs
	this.radRichTextBox.DeleteCodeBlock(codeBlockRangeStart);
// << radrichtextbox-features-code-block-block_2-cs
        }

        private void RegisterCommentStyle()
        {
// >> radrichtextbox-features-code-block-block_3-cs
	StyleDefinition commentJS = new StyleDefinition("CommentJS", StyleType.Character);
        commentJS.SpanProperties.ForeColor = Colors.Gray;
	commentJS.IsCustom = false;
	commentJS.IsPrimary = false;
	
	this.radRichTextBox.Document.CodeFormatter.RegisterClassificationType(ClassificationTypes.Comment, CodeLanguages.JavaScript, commentJS);
// << radrichtextbox-features-code-block-block_3-cs
        }

    }
}