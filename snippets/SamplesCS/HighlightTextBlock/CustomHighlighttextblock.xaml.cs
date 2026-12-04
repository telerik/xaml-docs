using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using Telerik.Windows.Controls;

namespace WpfApplication.SamplesCS.HighlightTextBlock
{
    public partial class CustomHighlighttextblock : Window
    {
        public CustomHighlighttextblock()
        {
            this.InitializeComponent();
        }

        // >> radhighlighttextblock-custom-highlighttextblock-inheriting_from_the_radhighlighttextblock_class_and_styling_the_matches-cs
        public class CustomHighlightTextBlock : RadHighlightTextBlock
        {
            protected override void HighlightTextRange(HighlightTextInfo info)
            {
                base.HighlightTextRange(info);

                info.TextRange.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.SemiBold);
                info.TextRange.ApplyPropertyValue(TextElement.BackgroundProperty, (SolidColorBrush)new BrushConverter().ConvertFrom("#F4FFFF"));
                info.TextRange.ApplyPropertyValue(TextElement.ForegroundProperty, (SolidColorBrush)new BrushConverter().ConvertFrom("#E60000"));
            }
        }
        // << radhighlighttextblock-custom-highlighttextblock-inheriting_from_the_radhighlighttextblock_class_and_styling_the_matches-cs


    }

    // >> radhighlighttextblock-custom-highlighttextblock-inheriting_from_the_radhighlighttextblock_class_and_removing_a_match-cs
    public class CustomHighlightTextBlock : RadHighlightTextBlock
    {
        protected override IEnumerable<HighlightTextInfo> GetHighlightInfos()
        {
            List<HighlightTextInfo> matches = base.GetHighlightInfos().ToList<HighlightTextInfo>();
            matches.RemoveAt(matches.Count - 1);
            return matches;
        }
    }
    // << radhighlighttextblock-custom-highlighttextblock-inheriting_from_the_radhighlighttextblock_class_and_removing_a_match-cs
}