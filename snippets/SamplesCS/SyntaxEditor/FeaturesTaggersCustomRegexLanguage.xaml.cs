using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using Telerik.Windows.Controls;
using Telerik.Windows.Controls.SyntaxEditor.Taggers;
using Telerik.Windows.Controls.SyntaxEditor.UI;
using Telerik.Windows.SyntaxEditor.Core.Editor;
using Telerik.Windows.SyntaxEditor.Core.Tagging;
using Telerik.Windows.SyntaxEditor.Core.Text;
using static WpfApplication.SamplesCS.SyntaxEditor.FeaturesTaggersCustomRegexLanguage;

namespace WpfApplication.SamplesCS.SyntaxEditor
{
    public partial class FeaturesTaggersCustomRegexLanguage : Window
    {
        RadSyntaxEditor syntaxEditor;
        BracketFoldingTagger foldingTagger;
        public FeaturesTaggersCustomRegexLanguage()
        {
            this.InitializeComponent();
            // >> radsyntaxeditor-features-taggers-custom-regex-language-block_3-cs
            JsonTagger jsonTagger = new JsonTagger(this.syntaxEditor);
            this.syntaxEditor.TaggersRegistry.RegisterTagger(jsonTagger);

            this.syntaxEditor.TextFormatDefinitions.AddLast(JsonTypes.Key,
                    new TextFormatDefinition(new SolidColorBrush(Colors.DarkSlateBlue)));

            this.syntaxEditor.TextFormatDefinitions.AddLast(JsonTypes.StringLiteral,
                    new TextFormatDefinition(new SolidColorBrush(Colors.DarkRed)));

            this.syntaxEditor.TextFormatDefinitions.AddLast(JsonTypes.Number,
                    new TextFormatDefinition(new SolidColorBrush(Colors.DarkGreen)));

            this.syntaxEditor.TextFormatDefinitions.AddLast(JsonTypes.TrueFalseNull,
                    new TextFormatDefinition(new SolidColorBrush(Colors.DarkBlue)));

            this.foldingTagger = new BracketFoldingTagger(this.syntaxEditor);
            this.syntaxEditor.TaggersRegistry.RegisterTagger(this.foldingTagger);
            // << radsyntaxeditor-features-taggers-custom-regex-language-block_3-cs
        }

        // >> radsyntaxeditor-features-taggers-custom-regex-language-block_1-cs
        public static class JsonTypes
        {
            static JsonTypes()
            {
                Key = new ClassificationType("Key");
                Number = new ClassificationType("Number");
                TrueFalseNull = new ClassificationType("TrueFalseNull");
                StringLiteral = new ClassificationType("StringLiteral");
            }

            public static ClassificationType Key
            {
                get;
                private set;
            }

            public static ClassificationType Number
            {
                get;
                private set;
            }

            public static ClassificationType TrueFalseNull
            {
                get;
                private set;
            }

            public static ClassificationType StringLiteral
            {
                get;
                private set;
            }
        }
        // << radsyntaxeditor-features-taggers-custom-regex-language-block_1-cs
    }
    // >> radsyntaxeditor-features-taggers-custom-regex-language-block_2-cs
    public class JsonTagger : TaggerBase<ClassificationTag>
    {
        public JsonTagger(ITextDocumentEditor editor)
            : base(editor)
        {
        }

        public override IEnumerable<TagSpan<ClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
        {
            string[] regexGroups = new string[] { "key", "stringLiteral", "number", "TFN" };

            foreach (var span in spans)
            {
                string spanText = span.GetText();
                string stringToMatch = PrepareRegexString();

                Regex regularExpression = new Regex(stringToMatch, RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture);
                MatchCollection matches = regularExpression.Matches(spanText);

                foreach (Match match in matches)
                {
                    foreach (var groupName in regexGroups)
                    {
                        if (match.Groups[groupName].Success)
                        {
                            int start = span.Start + match.Index;
                            TagSpan<ClassificationTag> tagSpan = CreateTagSpan(this.Document.CurrentSnapshot, start, match.Length, groupName);

                            yield return tagSpan;
                        }
                    }
                }
            }

            yield break;
        }

        private static string PrepareRegexString()
        {
            string keys = @"(?<key>\s\*""([^\\""\n]|\\.)\*""?\s\*)(?=:)";
            string stringLiterals = @"(?<stringLiteral>(?<=:)\s\*""([^\\""\n]|\\.)\*""?\s\*)";
            string numbers = @"(?<number>(-?)(0|([1-9][0-9]\*))(\\.[0-9]+)?)";
            string trueFalseNulls = @"(?<TFN>(true|false|null))";

            string[] xamlClassifications = new string[] { numbers, trueFalseNulls, stringLiterals, keys };

            StringBuilder builder = new StringBuilder();

            builder.Append(@"\s\*");
            for (int i = 0; i < xamlClassifications.Count() - 1; i++)
            {
                builder.AppendFormat("{0}|", xamlClassifications[i]);
            }
            builder.AppendFormat("{0}", xamlClassifications[xamlClassifications.Count() - 1]);
            builder.Append(@"\s\*");

            return builder.ToString();
        }

        private static TagSpan<ClassificationTag> CreateTagSpan(TextSnapshot snapshot, int start, int len, string groupName)
        {
            var textSnapshotSpan = new TextSnapshotSpan(snapshot, new Span(start, len));
            var classificationType = GetJsonClassificationType(groupName);
            var classificationTag = new ClassificationTag(classificationType);
            var tagSpan = new TagSpan<ClassificationTag>(textSnapshotSpan, classificationTag);

            return tagSpan;
        }

        private static ClassificationType GetJsonClassificationType(string typestring)
        {
            if (typestring == "key")
            {
                return JsonTypes.Key;
            }
            else if (typestring == "stringLiteral")
            {
                return JsonTypes.StringLiteral;
            }
            else if (typestring == "number")
            {
                return JsonTypes.Number;
            }
            else if (typestring == "TFN")
            {
                return JsonTypes.TrueFalseNull;
            }

            return null;
        }
    }
    // << radsyntaxeditor-features-taggers-custom-regex-language-block_2-cs

}