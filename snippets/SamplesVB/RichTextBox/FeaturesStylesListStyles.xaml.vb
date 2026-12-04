Imports System.Windows
Imports Telerik.Windows.Documents.Model
Imports Telerik.Windows.Documents.Lists

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FeaturesStylesListStyles
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub CreateList()
            ' >> radrichtextbox-features-styles-list-styles-block_2-vb
            Dim document As RadDocument = New RadDocument()
            Dim section As Section = New Section()
            document.Sections.Add(section)
            ' << radrichtextbox-features-styles-list-styles-block_2-vb

            ' >> radrichtextbox-features-styles-list-styles-block_4-vb
            Dim list As ListStyle = New ListStyle()
            ' << radrichtextbox-features-styles-list-styles-block_4-vb

            ' >> radrichtextbox-features-styles-list-styles-block_6-vb
            For levelIndex = 0 To 8
                Dim listLevel As ListLevelStyle = New ListLevelStyle()
                list.Levels.Add(listLevel)
            Next
            ' << radrichtextbox-features-styles-list-styles-block_6-vb

            ' >> radrichtextbox-features-styles-list-styles-block_8-vb
            For levelIndex = 0 To 8
                Dim isEven = levelIndex Mod 2 = 0
                list.Levels(levelIndex).StartingIndex = 1
                list.Levels(levelIndex).NumberingFormat = ListNumberingFormat.Decimal
                list.Levels(levelIndex).LevelText = If(isEven, "{" & levelIndex.ToString() & "}.", "o")
                list.Levels(levelIndex).Indent = 48 + levelIndex * 24
            Next
            ' << radrichtextbox-features-styles-list-styles-block_8-vb

            ' >> radrichtextbox-features-styles-list-styles-block_10-vb
            Dim documentList As DocumentList = New DocumentList(list, document)
            ' << radrichtextbox-features-styles-list-styles-block_10-vb
        End Sub

        Private Sub AddCustomList(document As RadDocument, list As ListStyle)
            ' >> radrichtextbox-features-styles-list-styles-block_12-vb
            Dim newList = document.AddCustomListStyle(list)
            Dim documentList As DocumentList = New DocumentList(newList, document)
            ' << radrichtextbox-features-styles-list-styles-block_12-vb

            ' >> radrichtextbox-features-styles-list-styles-block_14-vb
            For levelIndex = 0 To list.Levels.Count - 1
                Dim paragraph As Paragraph = New Paragraph()
                document.Sections.First.Blocks.Add(paragraph)
                paragraph.Inlines.Add(New Span(String.Format("ListLevel: {0}", levelIndex + 1)))
                paragraph.ListId = documentList.ID
                paragraph.ListLevel = levelIndex
            Next
            ' << radrichtextbox-features-styles-list-styles-block_14-vb

            ' >> radrichtextbox-features-styles-list-styles-block_16-vb
            For levelIndex = 0 To list.Levels.Count - 1
                Dim paragraph As Paragraph = New Paragraph()
                document.Sections.First.Blocks.Add(paragraph)
                paragraph.Inlines.Add(New Span(String.Format("ListLevel: {0}", levelIndex + 1)))
                documentList.AddParagraph(paragraph, levelIndex)
            Next
            ' << radrichtextbox-features-styles-list-styles-block_16-vb
        End Sub

    End Class
End Namespace
