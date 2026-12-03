using Telerik.Windows.Controls;
using System.Windows;
using Telerik.Windows.Documents.Model;
using Telerik.Windows.Documents.Lists;

namespace WpfApplication.SamplesCS.RichTextBox
{
    public partial class FeaturesStylesListStyles : Window
    {
        public FeaturesStylesListStyles()
        {
            this.InitializeComponent();
        }

        private void CreateList()
        {
            // >> radrichtextbox-features-styles-list-styles-block_1-cs
            RadDocument document = new RadDocument();
            Section section = new Section();
            document.Sections.Add(section);
            // << radrichtextbox-features-styles-list-styles-block_1-cs

            // >> radrichtextbox-features-styles-list-styles-block_3-cs
            ListStyle list = new ListStyle();
            // << radrichtextbox-features-styles-list-styles-block_3-cs

            // >> radrichtextbox-features-styles-list-styles-block_5-cs
            for (int levelIndex = 0; levelIndex < 9; levelIndex++)
            {
                ListLevelStyle listLevel = new ListLevelStyle();
                list.Levels.Add(listLevel);
            }
            // << radrichtextbox-features-styles-list-styles-block_5-cs

            // >> radrichtextbox-features-styles-list-styles-block_7-cs
            for (int levelIndex = 0; levelIndex < 9; levelIndex++)
            {
                bool isEven = (levelIndex % 2) == 0;
                list.Levels[levelIndex].StartingIndex = 1;
                list.Levels[levelIndex].NumberingFormat = ListNumberingFormat.Decimal;
                list.Levels[levelIndex].LevelText = isEven ? "{" + levelIndex + "}." : "o";
                list.Levels[levelIndex].Indent = 48 + (levelIndex * 24);
            }
            // << radrichtextbox-features-styles-list-styles-block_7-cs

            // >> radrichtextbox-features-styles-list-styles-block_9-cs
            DocumentList documentList = new DocumentList(list, document);
            // << radrichtextbox-features-styles-list-styles-block_9-cs
        }

        private void AddCustomList(RadDocument document, ListStyle list)
        {
            // >> radrichtextbox-features-styles-list-styles-block_11-cs
            ListStyle newList = document.AddCustomListStyle(list);
            DocumentList documentList = new DocumentList(newList, document);
            // << radrichtextbox-features-styles-list-styles-block_11-cs

            // >> radrichtextbox-features-styles-list-styles-block_13-cs
            for (int levelIndex = 0; levelIndex < list.Levels.Count; levelIndex++)
            {
                Paragraph paragraph = new Paragraph();
                document.Sections.First.Blocks.Add(paragraph);
                paragraph.Inlines.Add(new Span(string.Format("ListLevel: {0}", levelIndex + 1)));
                paragraph.ListId = documentList.ID;
                paragraph.ListLevel = levelIndex;
            }
            // << radrichtextbox-features-styles-list-styles-block_13-cs

            // >> radrichtextbox-features-styles-list-styles-block_15-cs
            for (int levelIndex = 0; levelIndex < list.Levels.Count; levelIndex++)
            {
                Paragraph paragraph = new Paragraph();
                document.Sections.First.Blocks.Add(paragraph);
                paragraph.Inlines.Add(new Span(string.Format("ListLevel: {0}", levelIndex + 1)));
                documentList.AddParagraph(paragraph, levelIndex);
            }
            // << radrichtextbox-features-styles-list-styles-block_15-cs
        }

    }
}