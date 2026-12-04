using Telerik.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Documents.Layout;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Model.Styles;

namespace WpfApplication.SamplesCS.RichTextBox
{
	public partial class FeaturesStylesStyles : Window
	{
		public FeaturesStylesStyles()
		{
			this.InitializeComponent();
		}

		private readonly RadRichTextBox editor = new RadRichTextBox();

		private void GetNormalStyle()
		{
			// >> radrichtextbox-features-styles-styles-block_1-cs
			StyleDefinition normalStyle = this.editor.Document.StyleRepository[RadDocumentDefaultStyles.NormalStyleName];
			// << radrichtextbox-features-styles-styles-block_1-cs
		}

		private void CreateStyles(Table table, Paragraph paragraph)
		{
			// >> radrichtextbox-features-styles-styles-block_2-cs

			StyleDefinition charStyle = new StyleDefinition();
			charStyle.Type = StyleType.Character;
			charStyle.SpanProperties.FontFamily = new FontFamily("Calibri");
			charStyle.SpanProperties.FontSize = Unit.PointToDip(20);
			charStyle.SpanProperties.ForeColor = Colors.Orange;
			charStyle.DisplayName = "charStyle";
			charStyle.Name = "charStyle";

			this.editor.Document.StyleRepository.Add(charStyle);
			// << radrichtextbox-features-styles-styles-block_2-cs

			// >> radrichtextbox-features-styles-styles-block_3-cs
			StyleDefinition paragraphStyle = new StyleDefinition();
			paragraphStyle.Type = StyleType.Paragraph;
			paragraphStyle.ParagraphProperties.Background = Colors.Red;
			paragraphStyle.ParagraphProperties.TextAlignment = RadTextAlignment.Center;
			paragraphStyle.DisplayName = "paragraphStyle";
			paragraphStyle.Name = "paragraphStyle";

			this.editor.Document.StyleRepository.Add(paragraphStyle);
			// << radrichtextbox-features-styles-styles-block_3-cs

			// >> radrichtextbox-features-styles-styles-block_4-cs
			StyleDefinition linkedParagraphStyle = new StyleDefinition();
			linkedParagraphStyle.Type = StyleType.Paragraph;
			linkedParagraphStyle.ParagraphProperties.Background = Colors.Yellow;
			linkedParagraphStyle.DisplayName = "linkedParagraphStyle";
			linkedParagraphStyle.Name = "linkedParagraphStyle";

			StyleDefinition linkedCharStyle = new StyleDefinition();
			linkedCharStyle.Type = StyleType.Character;
			linkedCharStyle.SpanProperties.FontWeight = FontWeights.Bold;
			linkedCharStyle.SpanProperties.FontSize = Unit.PointToDip(30);
			linkedCharStyle.SpanProperties.ForeColor = Colors.Purple;
			linkedCharStyle.DisplayName = "linkedCharStyle";
			linkedCharStyle.Name = "linkedCharStyle";
			linkedParagraphStyle.LinkedStyle = linkedCharStyle;

			this.editor.Document.StyleRepository.Add(linkedParagraphStyle);
			this.editor.Document.StyleRepository.Add(linkedCharStyle);
			// << radrichtextbox-features-styles-styles-block_4-cs

			// >> radrichtextbox-features-styles-styles-block_5-cs
			this.editor.ChangeStyleName("linkedParagraphStyle");
			// << radrichtextbox-features-styles-styles-block_5-cs

			// >> radrichtextbox-features-styles-styles-block_6-cs

			table.StyleName = RadDocumentDefaultStyles.DefaultTableGridStyleName;
			// << radrichtextbox-features-styles-styles-block_6-cs

			// >> radrichtextbox-features-styles-styles-block_7-cs

			paragraph.StyleName = RadDocumentDefaultStyles.GetHeadingStyleNameByIndex(1);
			// << radrichtextbox-features-styles-styles-block_7-cs

			// >> radrichtextbox-features-styles-styles-block_8-cs
			StyleDefinition normalStyle = this.editor.Document.StyleRepository[RadDocumentDefaultStyles.NormalStyleName];
			normalStyle.ParagraphProperties.AutomaticSpacingAfter = false;
			normalStyle.ParagraphProperties.SpacingAfter = 0;
			// << radrichtextbox-features-styles-styles-block_8-cs
		}

	}
}