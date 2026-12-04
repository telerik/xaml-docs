Imports System.Windows
Imports System.Windows.Media
Imports Telerik.Windows.Documents.FormatProviders.Html
Imports Telerik.Windows.Documents.FormatProviders.Xaml
Imports Telerik.Windows.Documents.Model

Namespace WpfApplication.SamplesCS.RichTextBox
    Public Partial Class FrequentlyAskedQuestions
        Inherits Window
        Public Sub New()
            Me.InitializeComponent()
        End Sub

        Private Sub SetDefaultStyle()
            ' >> radrichtextbox-frequently-asked-questions-block_2-vb
            Me.radRichTextBox1.FontFamily = New FontFamily("Comic Sans MS")
            Me.radRichTextBox1.FontSize = Unit.PointToDip(12)
            Me.radRichTextBox1.FontStyle = FontStyles.Italic
            Me.radRichTextBox1.FontWeight = FontWeights.Bold
            Me.radRichTextBox1.Foreground = Brushes.Red
            Me.radRichTextBox1.DocumentInheritsDefaultStyleSettings = True
            ' << radrichtextbox-frequently-asked-questions-block_2-vb
        End Sub

        ' >> radrichtextbox-frequently-asked-questions-block_3-vb
        Public Function GetXAML(document As RadDocument) As String
            Dim provider As XamlFormatProvider = New XamlFormatProvider()
            Return provider.Export(document)
        End Function
        ' << radrichtextbox-frequently-asked-questions-block_3-vb

        ' >> radrichtextbox-frequently-asked-questions-block_4-vb
        Public Function ImportHtml(content As String) As RadDocument
            Dim provider As HtmlFormatProvider = New HtmlFormatProvider()
            Return provider.Import(content)
        End Function
        ' << radrichtextbox-frequently-asked-questions-block_4-vb

        Private Sub InsertText(textToInsert As String)
            ' >> radrichtextbox-frequently-asked-questions-block_5-vb
            Me.radRichTextBox.Insert(textToInsert)
            ' << radrichtextbox-frequently-asked-questions-block_5-vb
        End Sub

        Private Sub SetPadding()
            ' >> radrichtextbox-frequently-asked-questions-block_7-vb
            Me.editor.Padding = New Thickness(0, 20, 100, 60)
            ' << radrichtextbox-frequently-asked-questions-block_7-vb
        End Sub

        Private Sub SetPageMargin()
            ' >> radrichtextbox-frequently-asked-questions-block_9-vb
            Me.editor.Document.LayoutMode = DocumentLayoutMode.Paged
            Me.editor.Document.SectionDefaultPageMargin = New Telerik.Windows.Documents.Layout.Padding(0, 20, 100, 60)
            ' << radrichtextbox-frequently-asked-questions-block_9-vb
        End Sub

    End Class
End Namespace
